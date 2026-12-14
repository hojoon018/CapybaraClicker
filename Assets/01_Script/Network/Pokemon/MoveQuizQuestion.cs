using UnityEngine;

// 기술 퀴즈 한 문제: 문제 포켓몬, 기술 이름, 정답(배울 수 있는지), 해설
public class MoveQuizQuestion
{
    public MoveQuizQuestion(PokemonData pokemon, Texture2D texture, string moveDisplayName, bool canLearn, string explanation)
    {
        Pokemon = pokemon;
        Texture = texture;
        MoveDisplayName = moveDisplayName;
        CanLearn = canLearn;
        Explanation = explanation;
    }

    public PokemonData Pokemon { get; }
    public Texture2D Texture { get; }
    public string MoveDisplayName { get; }
    public bool CanLearn { get; }
    public string Explanation { get; }
}
