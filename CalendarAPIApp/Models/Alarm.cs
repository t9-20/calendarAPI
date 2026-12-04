namespace CalendarAPIApp.Models;

public class Alarm
{
    public int Id { get; set; }
    public required string Date { get; set; }
    public required bool ToBeDeleted { get; set; }
    
    public required int EventId { get; set; }
    public required Event Event { get; set; }
}