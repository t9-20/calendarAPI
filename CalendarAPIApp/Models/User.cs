namespace CalendarAPIApp.Models;

public class User
{
    public string? Name { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required List<CanView> ViewableReasons { get; set; }
}