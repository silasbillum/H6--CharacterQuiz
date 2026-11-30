using api.Models.Multiplayer;
namespace api.Services;

public sealed partial class LobbyService
{
    public LobbySnapshot? GetLobby(string code)
    {
        var lobby = Find(code);

        if (lobby is null)
            return null;

        lock (lobby)
        {
            if (lobby.Started &&
                lobby.CurrentQuestion is not null &&
                !lobby.GameOver &&
                DateTimeOffset.UtcNow >= lobby.RoundEndsAt)
            {
                UpdateRoundAfterTimeExpires(lobby);
            }

            return lobby.Snapshot();
        }
    }

    public async Task<LobbySnapshot?> StartGameAsync(string code, string playerId)
    {
        var lobby = Find(code);

        if (lobby is null)
            return null;

        string difficulty;
        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);

            if (player is null || !player.IsHost || lobby.Players.Count < 2)
                return null;
            
            if(!lobby.Players.All(p => p.IsReady))
                return null;

            difficulty = lobby.Difficulty;
        }

        var character = await GetRandomCharacterAsync(difficulty);

        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);
            if (player is null || !player.IsHost || lobby.Players.Count < 2)
                return null;

            lobby.Started = true;
            lobby.StartedAt = DateTimeOffset.UtcNow;
            lobby.GameOver = false;

            StartRound(lobby, character);
            return lobby.Snapshot();
        }
    }

    public async Task<LobbySnapshot?> RestartGameAsync(string code, string playerId)
    {
        var lobby = Find(code);

        if (lobby is null)
            return null;

        string difficulty;
        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);

            if (player is null || !player.IsHost || !lobby.GameOver)
                return null;

            difficulty = lobby.Difficulty;
        }

        var character = await GetRandomCharacterAsync(difficulty);

        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);
            if (player is null || !player.IsHost || !lobby.GameOver)
                return null;

            foreach (var lobbyPlayer in lobby.Players)
            {
                lobbyPlayer.Score = 0;
                lobbyPlayer.CurrentStreak = 0;
                lobbyPlayer.BestStreak = 0;
                lobbyPlayer.CorrectGuesses = 0;
                lobbyPlayer.TotalGuesses = 0;
            }

            lobby.Started = true;
            lobby.StartedAt = DateTimeOffset.UtcNow;
            lobby.GameOver = false;

            StartRound(lobby, character);
            return lobby.Snapshot();
        }
    }
}
