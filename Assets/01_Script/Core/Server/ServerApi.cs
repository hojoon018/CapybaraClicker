// 게임 API 서버에 요청을 보내고 응답(ServerResponse)를 반환하는 정적 클래스

using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

public static class ServerApi
{
    // 서버 주소
    private const string BaseUrl = "http://127.0.0.13:8000";

    public async static UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다
        string finalUrl = BaseUrl + path;

        // 2. GET 요청을 보낸다
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            // 3. 요청을 보낸다 (비동기 함수이기때문에 기다려야 한다)
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + token);
                }

                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다.: {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public async static UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다
        string finalUrl = BaseUrl + path;

        // 2. POST 요청을 보낸다
        using (UnityWebRequest request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            // 3. 요청을 보낸다 (비동기 함수이기때문에 기다려야 한다)
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + token);
                }

                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다.: {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}