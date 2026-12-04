namespace CalendarAPIApp.Models;

public class Event
{
    public int Id { get; set; }
    public required string Date { get; set; }
    public required bool IsPassed {get; set;} 
    // this info already exist but this allows for faster searches (I think) 
    public required int NbDay { get; set; } // this is for event that are multi day long (it doesn't change anything)
    
    public required int ReasonId { get; set; }
    public required Reason Reason { get; set; }
    
    public required ICollection<Alarm> Alarms { get; set; } = new List<Alarm>();
}