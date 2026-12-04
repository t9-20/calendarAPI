namespace CalendarAPIApp.Models;

public class User
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    
    public required ICollection<CanView> CanViews { get; set; } = new List<CanView>();
}