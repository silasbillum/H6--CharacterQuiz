using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Services;

public sealed class ProfileService(ApplicationDbContext dbContext)
{

    public async Task<UserProfileResult?> GetUserProfileAsync(int userId)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(currentUser => currentUser.Id == userId);

        if (user is null)
        {
            return null;
        }

        var playerResults = await dbContext.GamePlayers
            .AsNoTracking()
            .Include(player => player.Game)
            .Where(player => player.UserId == userId)
            .ToListAsync();

        var recentGames = playerResults
            .OrderByDescending(player => player.Game.EndedAt ?? player.Game.StartedAt)
            .Take(10)
            .Select(player => new RecentGameResult(
                player.Game.Id,
                player.Game.GameMode,
                player.Game.Difficulty,
                player.Points,
                player.Streak,
                player.BestStreak,
                player.CorrectGuesses,
                player.Placement,
                player.Game.StartedAt,
                player.Game.EndedAt ?? player.Game.StartedAt))
            .ToList();

        var soloResults = playerResults
            .Where(player => string.Equals(
                player.Game.GameMode,
                "Solo",
                StringComparison.OrdinalIgnoreCase))
            .ToList();


            var soloCorrectGuesses = soloResults.Sum(player => player.CorrectGuesses);
            var soloTotalGuesses = soloResults.Sum(player => player.TotalGuesses);

            var soloCorrectPercentage = soloTotalGuesses == 0
                ? 0
                : Math.Round(
                    soloCorrectGuesses * 100.0 / soloTotalGuesses,
                    1);

        var multiplayerResults = playerResults
            .Where(player => string.Equals(
                player.Game.GameMode,
                "Multiplayer",
                StringComparison.OrdinalIgnoreCase))
            .ToList();

            var multiplayerCorrectGuesses =
            multiplayerResults.Sum(player => player.CorrectGuesses);

            var multiplayerTotalGuesses =
                multiplayerResults.Sum(player => player.TotalGuesses);

            var multiplayerCorrectPercentage = multiplayerTotalGuesses == 0
                ? 0
                : Math.Round(
                    multiplayerCorrectGuesses * 100.0 / multiplayerTotalGuesses,
                    1);

            var multiplayerWins = multiplayerResults.Count(
                player => player.Placement == 1);

            var multiplayerWinPercentage = multiplayerResults.Count == 0
                ? 0
                : Math.Round(
                    multiplayerWins * 100.0 / multiplayerResults.Count,
                    1);

            return new UserProfileResult(
                user.Id,
                user.Username,
                user.CreatedAt,
                soloResults.Count,
                soloResults.Count == 0 ? 0 : soloResults.Max(player => player.Points),
                soloCorrectGuesses,
                soloResults.Count == 0 ? 0 : soloResults.Max(player => player.BestStreak),
                soloCorrectPercentage,
                multiplayerResults.Count,
                multiplayerResults.Count == 0 ? 0 : multiplayerResults.Max(player => player.Points),
                multiplayerCorrectGuesses,
                multiplayerResults.Count == 0 ? 0 : multiplayerResults.Max(player => player.BestStreak),
                multiplayerCorrectPercentage,
                multiplayerWinPercentage,
                recentGames);
                }

            

}

public sealed record UserProfileResult(
    int Id, 
    string Username,
    DateTime CreatedAt,
    int SoloGames,
    int BestSoloPoints,
    int SoloCorrectGuesses,
    int SoloBestStreak,
    double SoloCorrectPercentage,
    int MultiplayerGames,
    int BestMultiplayerPoints,
    int MultiplayerCorrectGuesses,
    int MultiplayerBestStreak,
    double MultiplayerCorrectPercentage,
    double MultiplayerWinPercentage,
    IReadOnlyList<RecentGameResult> RecentGames
);

public sealed record RecentGameResult(
    int GameId,
    string GameMode,
    string Difficulty,
    int Points,
    int Streak,
    int BestStreak,
    int CorrectGuesses,
    int? Placement,
    DateTime StartedAt,
    DateTime EndedAt
);