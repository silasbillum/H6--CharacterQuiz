namespace api.Models.Multiplayer;

public class Player(
    string id,
    string name,
    bool isHost,
    int? userId)
{
    public string Id { get; } = id;
    public string Name { get; } = name;
    public int? UserId { get; } = userId;
    public bool IsHost { get; set; } = isHost;

    public bool IsReady { get; set; }
    public int Score { get; set; }
    public int CurrentStreak { get; set; }
    public int BestStreak { get; set; }
    public int CorrectGuesses { get; set; }
    public int TotalGuesses { get; set; }
}