using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventOrganisationWebAPIapp.Models;

    public class EventTasksContext : DbContext
    {
        public EventTasksContext (DbContextOptions<EventTasksContext> options)
            : base(options)
        {
        }

        public DbSet<EventOrganisationWebAPIapp.Models.EventTasks> EventTasks { get; set; } = default!;
    }
