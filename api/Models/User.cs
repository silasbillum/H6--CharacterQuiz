namespace api.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string HashPassword { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}