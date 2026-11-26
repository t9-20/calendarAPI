namespace CalendarAPIApp.Models;

public class Alarm
{
    public required string Date { get; set; }
    public required bool ToBeDeleted { get; set; }
    public required Event Event { get; set; }
}