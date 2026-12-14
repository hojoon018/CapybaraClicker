using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 도감 화면을 그리고 버튼·검색 입력을 매니저에 전달하는 UI
public class UI_Pokedex : MonoBehaviour
{
    private const string LoadingMessage = "불러오는 중...";
    private const string NotFoundMessage = "찾을 수 없어요";

    // PokeAPI 타입 이름 → 한글 타입 이름 (18개)
    private static readonly Dictionary<string, string> KoreanTypeNames = new Dictionary<string, string>
    {
        { "normal", "노말" },
        { "fire", "불꽃" },
        { "water", "물" },
        { "electric", "전기" },
        { "grass", "풀" },
        { "ice", "얼음" },
        { "fighting", "격투" },
        { "poison", "독" },
        { "ground", "땅" },
        { "flying", "비행" },
        { "psychic", "에스퍼" },
        { "bug", "벌레" },
        { "rock", "바위" },
        { "ghost", "고스트" },
        { "dragon", "드래곤" },
        { "dark", "악" },
        { "steel", "강철" },
        { "fairy", "페어리" },
    };

    [SerializeField] private TMP_Text _numberText;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _englishNameText;
    [SerializeField] private TMP_Text _typeText;
    [SerializeField] private TMP_Text _sizeText;
    [SerializeField] private RawImage _spriteImage;
    [SerializeField] private Button _previousButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private TMP_InputField _searchInput;
    [SerializeField] private Button _searchButton;
    [SerializeField] private TMP_Text _statusText;

    private PokedexManager _manager;
    private int _requestVersion;

    private async void Start()
    {
        // 1. 매니저를 기억하고 이벤트를 구독한다
        _manager = PokedexManager.Instance;
        _manager.OnPokemonLoaded += Draw;

        // 2. 버튼과 입력칸에 할 일을 연결한다
        _previousButton.onClick.AddListener(OnClickPrevious);
        _nextButton.onClick.AddListener(OnClickNext);
        _searchButton.onClick.AddListener(() => Search(_searchInput.text));
        _searchInput.onSubmit.AddListener(Search);

        // 3. 처음 값을 한 번 그린다 (아직 없으면 빈 화면을 그리고 1번을 요청한다)
        _statusText.text = string.Empty;
        if (_manager.CurrentData != null)
        {
            Draw(_manager.CurrentData, _manager.CurrentTexture);
            return;
        }

        DrawEmpty();
        await ShowWithStatus(_manager.ShowAsync("1"));
    }

    private void OnDestroy()
    {
        // 1. 매니저가 남아 있을 때만 구독을 해제한다
        if (_manager != null)
        {
            _manager.OnPokemonLoaded -= Draw;
        }
    }

    // 버튼: 이전 포켓몬
    private async void OnClickPrevious()
    {
        await ShowWithStatus(_manager.ShowPreviousAsync());
    }

    // 버튼: 다음 포켓몬
    private async void OnClickNext()
    {
        await ShowWithStatus(_manager.ShowNextAsync());
    }

    // 검색 버튼 또는 입력칸 Enter
    private async void Search(string text)
    {
        // 1. 빈 입력은 무시한다
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        // 2. 매니저에 검색을 맡긴다
        await ShowWithStatus(_manager.ShowAsync(text));
    }

    // 요청하는 동안 "불러오는 중"을 띄우고 버튼을 잠근다. 마지막 요청의 결과만 반영한다
    private async Task ShowWithStatus(Task<bool> request)
    {
        // 1. 이번 요청에 번호를 매기고, 불러오는 중 표시 + 버튼 잠금
        int version = ++_requestVersion;
        SetBusy(true);

        // 2. 결과를 기다린다 (예외가 나도 버튼이 잠긴 채로 남지 않게 실패로 처리한다)
        bool found;
        try
        {
            found = await request;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            found = false;
        }

        // 3. 그사이 화면이 파괴됐거나 더 새 요청이 시작됐으면 아무것도 하지 않는다
        if (this == null || version != _requestVersion)
        {
            return;
        }

        // 4. 잠금을 풀고, 못 찾았으면 지금 화면은 그대로 두고 메시지만 띄운다
        SetBusy(false);
        _statusText.text = found ? string.Empty : NotFoundMessage;
    }

    // 불러오는 중 표시와 이전·다음·검색 버튼 잠금을 켜고 끈다
    private void SetBusy(bool isBusy)
    {
        // 1. 버튼을 잠그거나 푼다
        _previousButton.interactable = !isBusy;
        _nextButton.interactable = !isBusy;
        _searchButton.interactable = !isBusy;

        // 2. 불러오는 중이면 메시지를 띄운다 (끝났을 때의 메시지는 호출한 쪽이 정한다)
        if (isBusy)
        {
            _statusText.text = LoadingMessage;
        }
    }

    // 매니저가 알려준 포켓몬을 화면에 그린다
    private void Draw(PokemonData data, Texture2D texture)
    {
        // 1. 번호와 이름 (한글 이름을 크게, 영어 이름은 작게. 한글 이름이 없으면 영어 이름만 크게)
        string englishName = char.ToUpperInvariant(data.name[0]) + data.name.Substring(1);
        bool hasKoreanName = !string.IsNullOrEmpty(data.koreanName);
        _numberText.text = $"No.{data.id:D3}";
        _nameText.text = hasKoreanName ? data.koreanName : englishName;
        _englishNameText.text = hasKoreanName ? englishName : string.Empty;

        // 2. 타입을 한글로 (사전에 없으면 영어 그대로, 여러 개면 / 로 잇는다)
        _typeText.text = string.Join(" / ", data.types.Select(slot =>
            KoreanTypeNames.TryGetValue(slot.type.name, out string koreanType) ? koreanType : slot.type.name));

        // 3. 키(데시미터 → m), 몸무게(헥토그램 → kg)
        _sizeText.text = $"{data.height / 10f:0.0} m   {data.weight / 10f:0.0} kg";

        // 4. 이미지 (씬에서 alpha를 0으로 숨겨 두었으므로 흰색으로 되돌려야 보인다. 이미지가 없으면 끈다)
        _spriteImage.texture = texture;
        _spriteImage.color = Color.white;
        _spriteImage.enabled = texture != null;
    }

    // 아직 아무것도 불러오지 않았을 때의 화면
    private void DrawEmpty()
    {
        // 1. 글자를 비우고 흰 네모가 보이지 않게 이미지를 끈다
        _numberText.text = "No.---";
        _nameText.text = string.Empty;
        _englishNameText.text = string.Empty;
        _typeText.text = string.Empty;
        _sizeText.text = string.Empty;
        _spriteImage.enabled = false;
    }
}
