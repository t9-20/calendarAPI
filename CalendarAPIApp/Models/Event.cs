namespace CalendarAPIApp.Models;

public class Event
{
    public required string Date { get; set; }
    public required bool IsPassed {get; set;} // this info already exist but this allows for faster searches (I think) 
    public required Reason Reason { get; set; }
    public required int NbDay { get; set; } // this is for event that are multi day long
}