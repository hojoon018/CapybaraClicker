using System;

#pragma warning disable IDE1006 // DTO는 JSON 키와 이름을 맞춰야 해서 소문자 필드를 쓴다

// PokeAPI pokemon 응답 중 도감에 필요한 값만 담는 DTO
[Serializable]
public class PokemonData
{
    public int id;
    public string name;
    public int height;
    public int weight;
    public PokemonTypeSlot[] types;
    public PokemonSprites sprites;
    public PokemonMoveSlot[] moves;
    public string koreanName; // JSON에는 없는 값. species API에서 받아 직접 채운다
}

// types 배열의 한 칸 ({ "slot": 1, "type": {...} })
[Serializable]
public class PokemonTypeSlot
{
    public int slot;
    public NamedResource type;
}

// PokeAPI에서 자주 나오는 { "name" : ..., "url": ... } 모양
[Serializable]
public class NamedResource
{
    public string name;
    public string url;
}

// moves 배열의 한 칸: 기술 하나와, 게임 버전별로 그 기술을 배우는 방법들
[Serializable]
public class PokemonMoveSlot
{
    public NamedResource move;
    public MoveVersionDetail[] version_group_details;
}

// 한 게임 버전에서 기술을 배우는 방법 (level-up, machine, egg, tutor 등)과 레벨
[Serializable]
public class MoveVersionDetail
{
    public int level_learned_at;
    public NamedResource move_learn_method;
    public NamedResource version_group;
}

// sprites 객체 중 정면 이미지 주소만
[Serializable]
public class PokemonSprites
{
    public string front_default;
}
