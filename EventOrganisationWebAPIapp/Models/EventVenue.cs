using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventOrganisationWebAPIapp.Models;

public class EventVenue
{
    [Key]
    public int ID { get; set; }

    public string? EventVenueName { get; set; }
    
    public string? Address { get; set; }

    [NotMapped]
    public string EventDetails 
    { 
        get { return EventVenueName + " " + Address; } 
    }

    public List<EventTasks>? EventLists { get; set; }
}