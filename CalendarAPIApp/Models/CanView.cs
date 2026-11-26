namespace CalendarAPIApp.Models;

public class CanView
{
    public required Reason Reason { get; set; }
    public required User User { get; set; }
    public required bool IsOwner {get; set;}
    
}