using api.Models.Multiplayer;
namespace api.Services;

public sealed partial class LobbyService
{
    private const int RoundSeconds = 30;

    public LobbySnapshot? SubmitAnswer(string code, string playerId, string answer)
    {
        var lobby = Find(code);

        if (lobby is null)
            return null;

        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);

            if (player is null || !lobby.Started || lobby.CurrentQuestion is null)
                return null;

            if (lobby.GameOver)
                return lobby.Snapshot();

            if (DateTimeOffset.UtcNow >= lobby.RoundEndsAt)
            {
                UpdateRoundAfterTimeExpires(lobby);
                return lobby.Snapshot();
            }

            // Each player can submit only once per round.
            if (lobby.AnsweredPlayers.Add(playerId))
            {
                player.TotalGuesses++;

                var answerType = answerService.GetAnswerType(
                    answer, lobby.CurrentQuestion);

                if (answerType is null)
                {
                    // Wrong answers reset the streak, but do not eliminate players.
                    player.CurrentStreak = 0;
                }
                else
                {
                    player.CurrentStreak++;
                    player.BestStreak = Math.Max(
                        player.BestStreak, player.CurrentStreak);

                    player.Score += scoringService.CalculatePoints(
                        answerType.Value,
                        player.CurrentStreak,
                        lobby.RoundEndsAt);

                    lobby.RoundHadCorrectAnswer = true;
                    player.CorrectGuesses++;
                }
            }

            if (lobby.AnsweredPlayers.Count >= lobby.Players.Count)
                RevealRoundOrEndGame(lobby);

            return lobby.Snapshot();
        }
    }

    public async Task<LobbySnapshot?> NextRoundAsync(string code, string playerId)
    {
        var lobby = Find(code);

        if (lobby is null)
            return null;

        string difficulty;
        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);

            if (player is null ||
                !player.IsHost ||
                !lobby.Started ||
                !lobby.RoundRevealed ||
                lobby.GameOver)
            {
                return null;
            }

            if (!lobby.RoundHadCorrectAnswer)
            {
                lobby.GameOver = true;
                lobby.RoundRevealed = false;
                return lobby.Snapshot();
            }

            difficulty = lobby.Difficulty;
        }

        var character = await GetRandomCharacterAsync(difficulty);

        lock (lobby)
        {
            var player = FindPlayer(lobby, playerId);
            if (player is null ||
                !player.IsHost ||
                !lobby.Started ||
                !lobby.RoundRevealed ||
                lobby.GameOver)
            {
                return lobby.Snapshot();
            }

            if (!lobby.RoundHadCorrectAnswer)
            {
                lobby.GameOver = true;
                lobby.RoundRevealed = false;
                return lobby.Snapshot();
            }

            StartRound(lobby, character);
            return lobby.Snapshot();
        }
    }

    private static void StartRound(Lobby lobby, Character? character)
    {
        lobby.AnsweredPlayers.Clear();
        lobby.RoundHadCorrectAnswer = false;
        lobby.CurrentQuestion = character;
        lobby.RoundEndsAt = DateTimeOffset.UtcNow.AddSeconds(RoundSeconds);
        lobby.RoundRevealed = false;
    }

    private static void UpdateRoundAfterTimeExpires(Lobby lobby)
    {
        if (!lobby.RoundHadCorrectAnswer)
            lobby.GameOver = true;
        else
            lobby.RoundRevealed = true;
    }

    private static void RevealRoundOrEndGame(Lobby lobby)
    {
        if (!lobby.RoundHadCorrectAnswer)
            lobby.GameOver = true;
        else
            lobby.RoundRevealed = true;
    }
}
