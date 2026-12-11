using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Networking;

// 입력칸의 두 수와 누른 연산 버튼을 서버 계산 API로 보내고 결과를 화면에 띄운다.
public class UI_Calculate : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div,
    }


    [SerializeField] private string _url = "http://127.0.0.13:8000/calculate";

    [SerializeField] private TMP_InputField _number1InputField;
    [SerializeField] private TMP_InputField _number2InputField;
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subtractButton;
    [SerializeField] private Button _multiplyButton;
    [SerializeField] private Button _divideButton;

    private void Start()
    {
        _addButton.onClick.AddListener(() => OnOperationClick(OperationType.Add));
        _subtractButton.onClick.AddListener(() => OnOperationClick(OperationType.Sub));
        _multiplyButton.onClick.AddListener(() => OnOperationClick(OperationType.Mul));
        _divideButton.onClick.AddListener(() => OnOperationClick(OperationType.Div));

    }

    public void OnOperationClick(OperationType type)
    {
        int number1 = int.Parse(_number1InputField.text);
        int number2 = int.Parse(_number2InputField.text);

        StartCoroutine(GetOperation(number1, number2, type));
    }

    private IEnumerator GetOperation(int number1, int number2, OperationType type)
    {
        // HTTP(문자열 전송 약속) 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고 있다

        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 1. 주소로 보낼 요청 객체를 만든다
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다.
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            yield break;
        }

        // HTTP 요청에 대한 응답 코드 확인
        // 성공 : 200번대
        // 나의 실패 : 400번대
        // 너의 실패 : 500번대
        Debug.Log(request.responseCode);

        // 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);

        _resultText.text = request.downloadHandler.text;

    }
}
