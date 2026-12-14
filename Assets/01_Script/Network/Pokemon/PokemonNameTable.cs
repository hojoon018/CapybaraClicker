using System;

#pragma warning disable IDE1006 // DTO는 JSON 키와 이름을 맞춰야 해서 소문자 필드를 쓴다

// PokemonKoreanNames.json 전체를 담는 DTO (JsonUtility는 맨 바깥이 배열인 JSON을 못 읽어서 한 번 감싼다)
[Serializable]
public class PokemonNameTable
{
    public PokemonNameEntry[] entries;
}

// 포켓몬 한 마리의 번호, 한글 이름, 영어 이름
[Serializable]
public class PokemonNameEntry
{
    public int id;
    public string ko;
    public string en;
}
