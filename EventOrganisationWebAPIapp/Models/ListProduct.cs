using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventOrganisationWebAPIapp.Models;

public class ListProduct
{
    [Key]
    public int ID { get; set; }

    public int EventTaskID { get; set; }

    [ForeignKey(nameof(EventTaskID))]
    public EventTasks? EventTasks { get; set; }

    public int ProductID { get; set; }

    [ForeignKey(nameof(ProductID))]
    public Product? Product { get; set; }
    
}