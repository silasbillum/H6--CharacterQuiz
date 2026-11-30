namespace api.Models.Multiplayer;

public sealed record LobbySnapshot(
    string Code,
    string Difficulty,
    bool Started,
    bool GameOver,
    bool RoundRevealed,
    DateTimeOffset StartedAt,
    Character? CurrentQuestion,
    DateTimeOffset RoundEndsAt,
    int AnsweredPlayers,
    IReadOnlyList<LobbyPlayerSnapshot> Players);