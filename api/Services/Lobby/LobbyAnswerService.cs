using api.Models.Multiplayer;
namespace api.Services;

public sealed class LobbyAnswerService
{
    public LobbyAnswerType? GetAnswerType(string answer, Character question)
    {
        if (string.IsNullOrWhiteSpace(answer))
            return null;

        var normalizedAnswer = Normalize(answer);

        if (normalizedAnswer == Normalize(question.CharacterName))
            return LobbyAnswerType.Character;

        if (normalizedAnswer == Normalize(question.ShowName))
            return LobbyAnswerType.Anime;

        return null;
    }

    private static string Normalize(string value) =>
    new string(value.Where(char.IsLetterOrDigit).ToArray())
        .ToLowerInvariant();
}

public enum LobbyAnswerType
{
    Character,
    Anime
}
