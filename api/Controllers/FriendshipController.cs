
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FriendshipController(
    FriendshipService friendshipService) : ControllerBase
{
    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var id) ? id : null;
    }

    // Search for users
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string username)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(username))
            return BadRequest("Username is required.");

        var users = await friendshipService.SearchUsersAsync(
            userId.Value,
            username.Trim());

        return Ok(users);
    }

    // Send a friend request
    [HttpPost("request/{receiverId:int}")]
    public async Task<IActionResult> SendRequest(int receiverId)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var success = await friendshipService.SendRequestAsync(
            userId.Value,
            receiverId);

        return success
            ? Ok("Friend request sent.")
            : BadRequest("Could not send friend request. The user may not exist, or a request/friendship already exists.");
    }

    // Get incoming friend requests
    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests()
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var requests = await friendshipService.GetRequestsAsync(
            userId.Value);

        return Ok(requests);
    }

    // Accept a friend request
    [HttpPut("accept/{requestId:int}")]
    public async Task<IActionResult> AcceptRequest(int requestId)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var success = await friendshipService.AcceptRequestAsync(
            userId.Value,
            requestId);

        return success
            ? Ok("Friend request accepted.")
            : NotFound("Friend request not found.");
    }

    // Reject a request or remove a friend
    [HttpDelete("{friendshipId:int}")]
    public async Task<IActionResult> RemoveFriendship(int friendshipId)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var success = await friendshipService.RemoveFriendshipAsync(
            userId.Value,
            friendshipId);

        return success
            ? NoContent()
            : NotFound("Friendship not found.");
    }

    // Get accepted friends
    [HttpGet]
    public async Task<IActionResult> GetFriends()
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var friends = await friendshipService.GetFriendsAsync(
            userId.Value);

        return Ok(friends);
    }
}
