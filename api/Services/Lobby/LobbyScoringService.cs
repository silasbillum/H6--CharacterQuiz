using api.Models.Multiplayer;
namespace api.Services;

public sealed class LobbyScoringService
{
    private const int RoundSeconds = 30;
    private const int CharacterAnswerPoints = 100;
    private const int AnimeAnswerPoints = 50;
    private const int MaxSpeedBonus = 100;
    private const int StreakBonusPercent = 10;
    private const int MaxStreakMultiplierPercent = 200;

    public int CalculatePoints(
        LobbyAnswerType answerType,
        int currentStreak,
        DateTimeOffset roundEndsAt)
    {
        var basePoints = answerType == LobbyAnswerType.Character
            ? CharacterAnswerPoints
            : AnimeAnswerPoints;

        var secondsRemaining = Math.Clamp(
            (int)Math.Ceiling(
                (roundEndsAt - DateTimeOffset.UtcNow).TotalSeconds),
            0,
            RoundSeconds);

        var speedBonus = MaxSpeedBonus * secondsRemaining / RoundSeconds;

        var streakMultiplier = Math.Min(
            100 + (currentStreak - 1) * StreakBonusPercent,
            MaxStreakMultiplierPercent);

        return (basePoints + speedBonus) * streakMultiplier / 100;
    }
}
