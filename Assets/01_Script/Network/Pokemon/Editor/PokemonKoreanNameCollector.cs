#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

// PokeAPI species에서 1~151번 한글·영어 이름을 모아 JSON 파일로 저장하는 에디터 전용 도구
public static class PokemonKoreanNameCollector
{
    private const string SavePath = "Assets/07_Data/PokemonKoreanNames.json";
    private const string SpeciesUrl = "https://pokeapi.co/api/v2/pokemon-species/";
    private const int RequestIntervalMs = 300;
    private const int MaxRetryCount = 3;
    private const int RetryDelayMs = 2000;

    [MenuItem("Tools/Pokedex/Collect Korean Names")]
    private static async void Collect()
    {
        // 1. 결과를 담을 배열을 만든다
        PokemonNameEntry[] entries = new PokemonNameEntry[PokedexManager.MaxId];

        try
        {
            for (int id = 1; id <= PokedexManager.MaxId; id++)
            {
                // 2. 진행 상황을 보여주고, 취소를 눌렀으면 저장하지 않고 멈춘다
                float progress = (float)id / PokedexManager.MaxId;
                if (EditorUtility.DisplayCancelableProgressBar("한글 이름 수집", $"{id} / {PokedexManager.MaxId}", progress))
                {
                    Debug.LogWarning("[Collector] 취소했습니다. 파일은 저장하지 않았습니다.");
                    return;
                }

                // 3. 한 마리씩 요청한다 (일시적인 네트워크 오류에 대비해 몇 번 다시 시도한다)
                string json = null;
                for (int attempt = 1; attempt <= MaxRetryCount && json == null; attempt++)
                {
                    using (UnityWebRequest request = UnityWebRequest.Get($"{SpeciesUrl}{id}"))
                    {
                        await request.SendWebRequest();
                        if (request.result == UnityWebRequest.Result.Success)
                        {
                            json = request.downloadHandler.text;
                            break;
                        }

                        Debug.LogWarning($"[Collector] {id}번 요청 실패 {attempt}/{MaxRetryCount} ({request.responseCode}): {request.error}");
                    }

                    await Task.Delay(RetryDelayMs);
                }

                // 4. 끝내 실패하면 반쪽짜리 파일이 되지 않게 저장하지 않고 멈춘다
                if (json == null)
                {
                    Debug.LogError($"[Collector] {id}번을 받지 못해 중단했습니다. 파일은 저장하지 않았습니다.");
                    return;
                }

                // 5. names 배열에서 language.name이 "ko"인 항목을 찾는다
                JObject root = JObject.Parse(json);
                JToken korean = root["names"]?.FirstOrDefault(n => (string)n["language"]?["name"] == "ko");

                entries[id - 1] = new PokemonNameEntry
                {
                    id = id,
                    ko = (string)korean?["name"] ?? string.Empty,
                    en = (string)root["name"],
                };

                // 6. 서버에 부담을 주지 않게 간격을 둔다
                await Task.Delay(RequestIntervalMs);
            }

            // 7. JSON으로 바꿔 파일로 저장하고, Unity가 새 파일을 알아채게 한다
            PokemonNameTable table = new PokemonNameTable { entries = entries };
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
            File.WriteAllText(SavePath, JsonUtility.ToJson(table, true));
            AssetDatabase.Refresh();
            Debug.Log($"[Collector] 저장 완료: {SavePath}");
        }
        finally
        {
            // 8. 성공, 실패, 취소 어느 경우든 진행 창을 닫는다
            EditorUtility.ClearProgressBar();
        }
    }
}
#endif
