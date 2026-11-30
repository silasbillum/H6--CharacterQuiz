namespace api.Models.Multiplayer;

public sealed record LobbyPlayerSnapshot(
    string Id,
    int? UserId,
    string Name,
    bool IsHost,
    bool IsReady,
    int Score,
    int CurrentStreak,
    int BestStreak,
    int TotalGuesses,
    int CorrectGuesses);