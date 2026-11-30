using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Services;

public class FriendshipService (ApplicationDbContext dbContext)
{
    public async Task<List<FriendUserDto>> SearchUsersAsync( int currentUserId, string username)
    {
        return await dbContext.Users
            .AsNoTracking()
            .Where(user =>
                user.Id != currentUserId &&
                user.Username.ToLower().Contains(username.ToLower()))
                .OrderBy(user => user.Username)
                .Take(10)
                .Select(user => new FriendUserDto(
                    user.Id,
                    user.Username))
                    .ToListAsync();
    
    }

    public async Task<bool> SendRequestAsync( int senderId, int receiverId)
    {
        if (senderId == receiverId)
        {
            return false;
        }


        var receiverExists = await dbContext.Users
            .AnyAsync(user => user.Id == receiverId);

            if (!receiverExists)
            {
                return false;
            }

        var existingRequest = await dbContext.Friendships
            .AnyAsync(friendship =>
                (friendship.SenderId == senderId &&
                 friendship.ReceiverId == receiverId) ||
                (friendship.SenderId == receiverId &&
                 friendship.ReceiverId == senderId));

            if (existingRequest)
            {
                return false;
            }

        dbContext.Friendships.Add(new Friendship
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Status = "Pending"
        });

        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<List<FriendUserDto>> GetRequestsAsync(int userId)
    {
        return await dbContext.Friendships
            .Where(friendship =>
                friendship.ReceiverId == userId &&
                friendship.Status == "Pending")
            .Join(
                dbContext.Users,
                friendship => friendship.SenderId,
                user => user.Id,
                (friendship, user) => new FriendUserDto(
                user.Id,
                user.Username,
                friendship.Id))
            .ToListAsync();
    }

    public async Task<bool> AcceptRequestAsync(int userId, int requestId)
    {
        var request = await dbContext.Friendships
            .FirstOrDefaultAsync(friendship =>
                friendship.Id == requestId &&
                friendship.ReceiverId == userId &&
                friendship.Status == "Pending");

        if (request == null)
        {
            return false;
        }

        request.Status = "Accepted";
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveFriendshipAsync(int userId, int friendshipId)
    {
        var friendship = await dbContext.Friendships
            .FirstOrDefaultAsync(friendship =>
                friendship.Id == friendshipId &&
                (friendship.SenderId == userId ||
                 friendship.ReceiverId == userId));
        
        if (friendship is null)
        {
            return false;
        }

        dbContext.Friendships.Remove(friendship);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<List<FriendUserDto>> GetFriendsAsync(int userId)
    {
        return await dbContext.Friendships
            .Where(friendship =>
                friendship.Status == "Accepted" &&
                (friendship.SenderId == userId ||
                friendship.ReceiverId == userId))
            .Select(friendship => new
            {
                FriendshipId = friendship.Id,
                FriendId = friendship.SenderId == userId
                    ? friendship.ReceiverId
                    : friendship.SenderId
            })
            .Join(
                dbContext.Users,
                friendship => friendship.FriendId,
                user => user.Id,
                (friendship, user) => new FriendUserDto(
                    user.Id,
                    user.Username,
                    friendship.FriendshipId))
            .ToListAsync();
    }
}

public record FriendUserDto(
    int UserId,
    string Username,
    int? FriendshipId = null);