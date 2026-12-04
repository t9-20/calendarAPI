using Microsoft.EntityFrameworkCore;
using CalendarAPIApp.Models;
namespace CalendarAPIApp.Models;
using Microsoft.EntityFrameworkCore;
public class AlarmContext(DbContextOptions<AlarmContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<CalendarAPIApp.Models.Alarm> Alarm { get; set; } = default!;
    public DbSet<CalendarAPIApp.Models.Event> Event { get; set; } = default!;
    public DbSet<CalendarAPIApp.Models.CanView> CanView { get; set; } = default!;
    public DbSet<CalendarAPIApp.Models.Reason> Reason { get; set; } = default!;
}
