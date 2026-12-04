namespace CalendarAPIApp.Models;

public class Reason
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public char RepeatRule { get; set; } // this is a character between D,W,M,Y representing
                                         // on witch basis should an event repeat
    public int RepeatRuleMult { get; set; }
    public int NbRepeat { get; set; }
    
    public required ICollection<CanView> Viewers { get; set; } = new List<CanView>();
}