namespace CalendarAPIApp.Models;

public class Reason
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public char RepeatRule { get; set; }
    public int RepeatRuleMult { get; set; }
    public int NbRepeat { get; set; }
    public required List<CanView> Viewers { get; set; }
}