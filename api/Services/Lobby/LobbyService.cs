using System.Collections.Concurrent;
using api.Models.Multiplayer;
using Microsoft.Extensions.DependencyInjection;

namespace api.Services;

public sealed partial class LobbyService
{
    private const int MaxPlayers = 4;
    private readonly ConcurrentDictionary<string, Lobby> lobbies = new();

    private readonly LobbyScoringService scoringService;
    private readonly LobbyAnswerService answerService;
    private readonly IServiceScopeFactory scopeFactory;

    public LobbyService(
        LobbyScoringService scoringService,
        LobbyAnswerService answerService,
        IServiceScopeFactory scopeFactory)
    {
        this.scoringService = scoringService;
        this.answerService = answerService;
        this.scopeFactory = scopeFactory;
    }

    public LobbySnapshot CreateLobby(string playerName, int? userId, string difficulty)
    {
        Lobby lobby;

        do
        {
            lobby = new Lobby(CreateCode(), difficulty);
        } while (!lobbies.TryAdd(lobby.Code, lobby));

        lock (lobby)
        {
            lobby.Players.Add(new Player(
                Guid.NewGuid().ToString(), playerName, true, userId));

            return lobby.Snapshot();
        }
    }

    private async Task<Character?> GetRandomCharacterAsync(string difficulty)
    {
        using var scope = scopeFactory.CreateScope();
        var gameService = scope.ServiceProvider.GetRequiredService<GameService>();
        return await gameService.GetRandomCharacterAsync(difficulty);
    }

    public LobbySnapshot? JoinLobby(string code, string playerName, int? userId)
    {
        var lobby = Find(code);

        if (lobby is null)
            return null;

        lock (lobby)
        {
            if (lobby.Started || lobby.Players.Count >= MaxPlayers)
                return null;

            lobby.Players.Add(new Player(
                Guid.NewGuid().ToString(), playerName, false, userId));

            return lobby.Snapshot();
        }
    }

    public LobbySnapshot? SetReady(string code, string playerId, bool isReady)
    {
        var lobby = Find(code);

        if (lobby is null)
            return null;

        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);

            if (player is null)
                return null;

            player.IsReady = isReady;
            return lobby.Snapshot();
        }
    }

    
        public bool LeaveLobby(string code, string playerId)
        {
            var lobby = Find(code);

            if (lobby is null)
                return false;

            lock (lobby)
            {
                var player = FindPlayer(lobby, playerId);

                if (player is null)
                    return false;

                // Remove the player.
                lobby.Players.Remove(player);

                // Remove them from the answered players.
                lobby.AnsweredPlayers.Remove(playerId);

                // Delete the lobby if nobody remains.
                if (lobby.Players.Count == 0)
                {
                    lobbies.TryRemove(lobby.Code, out _);
                    return true;
                }

                // Transfer host ownership.
                if (player.IsHost)
                {
                    lobby.Players[0].IsHost = true;
                }

                return true;
            }
        }



    private Lobby? Find(string code) =>
        lobbies.TryGetValue(code.Trim().ToUpperInvariant(), out var lobby)
            ? lobby
            : null;

    private static Player? FindPlayer(Lobby lobby, string playerId) =>
        lobby.Players.FirstOrDefault(player => player.Id == playerId);

    private static string CreateCode() =>
        Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
}
