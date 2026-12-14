using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

// 포켓몬 데이터를 요청·파싱·캐시하고, 지금 보고 있는 포켓몬을 관리하는 매니저
public class PokedexManager : SingletonBehaviour<PokedexManager>
{
    public const int MaxId = 1025;
    private const string BaseUrl = "https://pokeapi.co/api/v2/";
    private const int QuizAttemptCount = 5;

    [SerializeField] private TextAsset _nameTableJson;

    private readonly Dictionary<int, PokemonData> _pokemonCache = new Dictionary<int, PokemonData>();
    private readonly Dictionary<string, int> _nameToId = new Dictionary<string, int>();
    private readonly Dictionary<int, Texture2D> _textureCache = new Dictionary<int, Texture2D>();
    private readonly Dictionary<string, int> _koreanToId = new Dictionary<string, int>();
    private readonly Dictionary<string, string> _moveKoreanNameCache = new Dictionary<string, string>();
    private PokemonNameEntry[] _nameEntries = Array.Empty<PokemonNameEntry>();
    private int _requestVersion;

    // 데이터와 이미지가 모두 준비되면 알린다 (이미지가 없는 포켓몬이면 Texture2D는 null)
    public event Action<PokemonData, Texture2D> OnPokemonLoaded;

    public int CurrentId { get; private set; }
    public PokemonData CurrentData { get; private set; }
    public Texture2D CurrentTexture { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        // 1. 이름 사전 파일이 연결되지 않았으면 경고만 남긴다 (번호·영어 검색은 계속 된다)
        if (_nameTableJson == null)
        {
            Debug.LogWarning("[Pokedex] 이름 사전(TextAsset)이 연결되지 않았습니다.");
            return;
        }

        // 2. 파일 내용을 DTO로 바꾼다
        PokemonNameTable table = JsonUtility.FromJson<PokemonNameTable>(_nameTableJson.text);
        _nameEntries = table.entries;

        // 3. 한글 이름 → 번호, 영어 이름 → 번호 사전을 채운다
        foreach (PokemonNameEntry entry in _nameEntries)
        {
            if (!string.IsNullOrEmpty(entry.ko))
            {
                _koreanToId[entry.ko] = entry.id;
            }

            _nameToId[entry.en] = entry.id;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        // 1. 받아 둔 텍스처를 모두 파괴한다 (직접 만든 텍스처는 자동으로 정리되지 않는다)
        foreach (Texture2D texture in _textureCache.Values)
        {
            Destroy(texture);
        }

        // 2. 사전을 비운다
        _textureCache.Clear();
    }

    // 번호, 한글 이름, 영어 이름(앞부분만 써도 됨)으로 포켓몬을 보여준다. 못 찾았거나 더 새 요청에 밀리면 false
    public async Task<bool> ShowAsync(string query)
    {
        // 1. 이번 요청에 번호를 매긴다 (끝났을 때 더 새 요청이 있으면 결과를 버린다)
        int version = ++_requestVersion;

        // 2. 검색어를 번호로 바꾼다 (사전에 없으면 입력 그대로 서버에 물어본다)
        int resolvedId = ResolveId(query);
        string idOrName = resolvedId > 0 ? resolvedId.ToString() : query;

        // 3. 데이터를 불러온다
        PokemonData data = await LoadAsync(idOrName);
        if (data == null)
        {
            return false;
        }

        // 4. 한글 이름이 아직 없으면 받아 온다 (실패해도 영어 이름으로 보여준다)
        if (data.koreanName == null)
        {
            data.koreanName = await LoadKoreanNameAsync(data.id);
        }

        // 5. 이미지를 불러온다 (이미지가 없는 포켓몬도 있어서, 실패하면 이미지 없이 보여준다)
        Texture2D texture = await LoadTextureAsync(data);

        // 6. 기다리는 동안 더 새 요청이 시작됐으면 화면을 바꾸지 않는다 (데이터는 캐시에 남는다)
        if (version != _requestVersion)
        {
            return false;
        }

        // 7. 지금 보고 있는 포켓몬을 바꾸고 알린다
        CurrentId = data.id;
        CurrentData = data;
        CurrentTexture = texture;
        OnPokemonLoaded?.Invoke(data, texture);
        return true;
    }

    // 다음 번호를 보여준다 (151 다음은 1)
    public Task<bool> ShowNextAsync()
    {
        // 1. 끝이면 처음으로 넘긴다
        int nextId = CurrentId >= MaxId ? 1 : CurrentId + 1;
        return ShowAsync(nextId.ToString());
    }

    // 이전 번호를 보여준다 (1 이전은 151)
    public Task<bool> ShowPreviousAsync()
    {
        // 1. 처음이면 끝으로 넘긴다
        int previousId = CurrentId <= 1 ? MaxId : CurrentId - 1;
        return ShowAsync(previousId.ToString());
    }

    // 번호나 영어 이름으로 포켓몬을 불러온다. 실패하면 null
    public async Task<PokemonData> LoadAsync(string idOrName)
    {
        // 1. 입력을 정리한다 (앞뒤 공백 제거 + 소문자)
        string key = (idOrName ?? string.Empty).Trim().ToLowerInvariant();
        if (key.Length == 0)
        {
            Debug.LogWarning("[Pokedex] 빈 입력입니다.");
            return null;
        }

        // 2. 번호인지 확인하고, 이름이면 이름→번호 사전에서 찾아본다 (없으면 id는 0)
        bool isNumber = int.TryParse(key, out int id);
        if (!isNumber)
        {
            _nameToId.TryGetValue(key, out id);
        }

        // 3. 캐시에 있으면 요청하지 않고 바로 돌려준다
        if (_pokemonCache.TryGetValue(id, out PokemonData cached))
        {
            Debug.Log($"[Pokedex] 캐시 사용: {key} → {id}");
            return cached;
        }

        // 4. 번호가 도감 범위 밖이면 요청하지 않는다
        if (isNumber && (id < 1 || id > MaxId))
        {
            Debug.LogWarning($"[Pokedex] 도감 범위(1~{MaxId}) 밖: {id}");
            return null;
        }

        // 5. 서버에 요청한다 ("025"처럼 들어와도 "25"로 보낸다)
        string requestKey = isNumber ? id.ToString() : key;
        string json = await GetTextAsync($"{BaseUrl}pokemon/{requestKey}");
        if (json == null)
        {
            return null;
        }

        // 6. JSON을 DTO로 바꾸고, 이름으로 찾았을 때도 도감 범위를 확인한다
        PokemonData data = JsonUtility.FromJson<PokemonData>(json);
        if (data.id < 1 || data.id > MaxId)
        {
            Debug.LogWarning($"[Pokedex] 도감 범위(1~{MaxId}) 밖: {data.name}({data.id})");
            return null;
        }

        // 7. 두 사전에 모두 저장한다
        _pokemonCache[data.id] = data;
        _nameToId[data.name] = data.id;
        return data;
    }

    // 무작위 포켓몬과 기술로 "이 기술을 배울 수 있을까?" 문제를 만든다. 실패하면 null
    public async Task<MoveQuizQuestion> CreateMoveQuizAsync()
    {
        for (int attempt = 0; attempt < QuizAttemptCount; attempt++)
        {
            // 1. 문제로 낼 포켓몬을 무작위로 불러온다 (지금 도감 화면은 바꾸지 않는다)
            PokemonData target = await LoadAsync(UnityEngine.Random.Range(1, MaxId + 1).ToString());
            if (target == null)
            {
                continue;
            }

            // 2. 정답(O/X)을 반반으로 정하고, 그에 맞는 기술을 고른다 (못 고르면 다른 포켓몬으로 다시)
            HashSet<string> learnable = GetLearnableMoves(target);
            bool canLearn = UnityEngine.Random.value < 0.5f;
            string moveName = null;
            if (canLearn && learnable.Count > 0)
            {
                moveName = learnable.ElementAt(UnityEngine.Random.Range(0, learnable.Count));
            }
            else if (!canLearn)
            {
                moveName = await PickUnlearnableMoveAsync(learnable);
            }

            if (moveName == null)
            {
                continue;
            }

            // 3. 포켓몬 한글 이름, 이미지, 기술 한글 이름을 준비한다 (모두 캐시를 거친다)
            if (target.koreanName == null)
            {
                target.koreanName = await LoadKoreanNameAsync(target.id);
            }

            Texture2D texture = await LoadTextureAsync(target);
            string moveKoreanName = await LoadMoveKoreanNameAsync(moveName);

            // 4. 해설과 함께 문제를 만들어 돌려준다
            string explanation = canLearn ? "배울 수 있어요!" : "배울 수 없어요!";
            return new MoveQuizQuestion(target, texture, moveKoreanName ?? moveName, canLearn, explanation);
        }

        Debug.LogWarning("[Pokedex] 퀴즈 문제를 만들지 못했습니다.");
        return null;
    }

    // 다른 포켓몬 하나를 불러와, 그 포켓몬은 배우지만 문제 포켓몬의 기술 목록에는 아예 없는 기술을 고른다. 없으면 null
    private async Task<string> PickUnlearnableMoveAsync(HashSet<string> targetLearnable)
    {
        // 1. 비교할 포켓몬을 무작위로 불러온다
        PokemonData other = await LoadAsync(UnityEngine.Random.Range(1, MaxId + 1).ToString());
        if (other == null)
        {
            return null;
        }

        // 2. 그 포켓몬의 기술 중 문제 포켓몬이 못 배우는 것만 남긴다
        List<string> candidates = GetLearnableMoves(other).Where(move => !targetLearnable.Contains(move)).ToList();

        // 3. 하나를 무작위로 고른다
        return candidates.Count > 0 ? candidates[UnityEngine.Random.Range(0, candidates.Count)] : null;
    }

    // 배울 수 있는 기술 이름을 모은다 (moves 목록에 있으면 레벨업·기술머신·알·가르침 등 어떤 방법으로든 배울 수 있다)
    private static HashSet<string> GetLearnableMoves(PokemonData pokemon)
    {
        // 1. 결과를 담을 집합을 만든다 (같은 이름이 두 번 들어가지 않는다)
        HashSet<string> result = new HashSet<string>();
        if (pokemon.moves == null)
        {
            return result;
        }

        // 2. 목록에 있는 기술 이름을 모두 넣는다
        foreach (PokemonMoveSlot slot in pokemon.moves)
        {
            result.Add(slot.move.name);
        }

        return result;
    }

    // move API에서 기술의 한글 이름을 받는다. 실패하면 null
    private async Task<string> LoadMoveKoreanNameAsync(string moveName)
    {
        // 1. 캐시에 있으면 바로 돌려준다
        if (_moveKoreanNameCache.TryGetValue(moveName, out string cached))
        {
            return cached;
        }

        // 2. move 정보를 요청한다
        string json = await GetTextAsync($"{BaseUrl}move/{moveName}");
        if (json == null)
        {
            return null;
        }

        // 3. names 배열에서 language.name이 "ko"인 항목의 name을 꺼내 캐시한다
        JObject root = JObject.Parse(json);
        JToken korean = root["names"]?.FirstOrDefault(n => (string)n["language"]?["name"] == "ko");
        string koreanName = (string)korean?["name"];
        if (koreanName != null)
        {
            _moveKoreanNameCache[moveName] = koreanName;
        }

        return koreanName;
    }

    // 검색어를 번호로 바꾼다 (번호 → 한글 → 영어, 각각 정확히 일치를 먼저, 그다음 앞부분 일치). 못 찾으면 0
    private int ResolveId(string query)
    {
        // 1. 입력을 정리한다
        string key = (query ?? string.Empty).Trim().ToLowerInvariant();
        if (key.Length == 0)
        {
            return 0;
        }

        // 2. 번호
        if (int.TryParse(key, out int id))
        {
            return id;
        }

        // 3. 한글 이름 (정확히 일치 → 앞부분 일치)
        if (_koreanToId.TryGetValue(key, out id))
        {
            return id;
        }

        PokemonNameEntry entry = _nameEntries.FirstOrDefault(e => e.ko.StartsWith(key, StringComparison.Ordinal));
        if (entry != null)
        {
            return entry.id;
        }

        // 4. 영어 이름 (정확히 일치 → 앞부분 일치)
        if (_nameToId.TryGetValue(key, out id))
        {
            return id;
        }

        entry = _nameEntries.FirstOrDefault(e => e.en.StartsWith(key, StringComparison.Ordinal));
        return entry != null ? entry.id : 0;
    }

    // species API에서 한글 이름을 받는다. 실패하면 null
    private async Task<string> LoadKoreanNameAsync(int id)
    {
        // 1. species 정보를 요청한다
        string json = await GetTextAsync($"{BaseUrl}pokemon-species/{id}");
        if (json == null)
        {
            return null;
        }

        // 2. names 배열에서 language.name이 "ko"인 항목의 name을 꺼낸다
        JObject root = JObject.Parse(json);
        JToken korean = root["names"]?.FirstOrDefault(n => (string)n["language"]?["name"] == "ko");
        return (string)korean?["name"];
    }

    // 포켓몬 정면 이미지를 받아 도트가 선명하게 보이도록 설정한다. 실패하면 null
    private async Task<Texture2D> LoadTextureAsync(PokemonData data)
    {
        // 1. 캐시에 있으면 바로 돌려준다
        if (_textureCache.TryGetValue(data.id, out Texture2D cached))
        {
            return cached;
        }

        // 2. 이미지 주소가 없으면 실패
        string url = data.sprites?.front_default;
        if (string.IsNullOrEmpty(url))
        {
            Debug.LogWarning($"[Pokedex] 이미지 주소 없음: {data.name}");
            return null;
        }

        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            // 3. 이미지를 받는다
            await request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"[Pokedex] 이미지 요청 실패 ({request.responseCode}): {url}\n{request.error}");
                return null;
            }

            // 4. 기다리는 동안 매니저가 파괴됐으면 텍스처를 만들지 않는다 (OnDestroy가 정리할 수 없으므로)
            if (this == null)
            {
                return null;
            }

            // 5. 텍스처를 꺼내 도트가 뭉개지지 않게 Point로 두고 캐시한다
            Texture2D texture = DownloadHandlerTexture.GetContent(request);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            _textureCache[data.id] = texture;
            return texture;
        }
    }

    // 주소로 GET 요청을 보내 본문 문자열을 돌려준다. 실패하면 null
    private async Task<string> GetTextAsync(string url)
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            // 1. 응답을 기다린다
            await request.SendWebRequest();

            // 2. 실패(404, 네트워크 오류)하면 경고를 남기고 null을 돌려준다
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"[Pokedex] 요청 실패 ({request.responseCode}): {url}\n{request.error}");
                return null;
            }

            // 3. 성공하면 본문을 돌려준다
            return request.downloadHandler.text;
        }
    }
}
