namespace CalendarAPIApp.Models;

public class CanView
{
    public int Id { get; set; }
    public int ReasonId { get; set; }
    public int UserId { get; set; }
    
    public required Reason Reason { get; set; }
    public required User User { get; set; }
    
    public required bool IsOwner {get; set;}
}