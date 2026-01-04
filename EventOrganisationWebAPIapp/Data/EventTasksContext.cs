using EventOrganisationWebAPIapp.Models;
using Microsoft.EntityFrameworkCore;

namespace EventOrganisationWebAPIapp.Data;

public class EventTasksContext : DbContext
{
    public EventTasksContext (DbContextOptions<EventTasksContext> options)
        : base(options)
    {
    }

    public DbSet<EventTasks> EventTasks { get; set; } = default!;
    public DbSet<EventVenue> EventVenues { get; set; } = default!;
    public DbSet<Product> Products { get; set; } = default!;
    public DbSet<ListProduct> ListProducts { get; set; } = default!;
}