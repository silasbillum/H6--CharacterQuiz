namespace api.Models.Multiplayer;

public class Lobby(string code, string difficulty)
{
    public string Code { get; } = code;
    public string Difficulty { get; } = difficulty;
    public List<Player> Players { get; } = [];
    public HashSet<string> AnsweredPlayers { get; } = [];

    public bool Started { get; set; }
    public Character? CurrentQuestion { get; set; }
    public DateTimeOffset RoundEndsAt { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public bool GameOver { get; set; }
    public bool RoundHadCorrectAnswer { get; set; }
    public bool RoundRevealed { get; set; }

    public LobbySnapshot Snapshot() => new(
        Code,
        Difficulty,
        Started,
        GameOver,
        RoundRevealed,
        StartedAt,
        CurrentQuestion,
        RoundEndsAt,
        AnsweredPlayers.Count,
        Players.Select(player => new LobbyPlayerSnapshot(
            player.Id,
            player.UserId,
            player.Name,
            player.IsHost,
            player.IsReady,
            player.Score,
            player.CurrentStreak,
            player.BestStreak,
            player.TotalGuesses,
            player.CorrectGuesses)).ToList());
}