using System.ComponentModel.DataAnnotations;

namespace APBD_C5.Models;

public class ComponentType
{
    [Key]
    public int Id { get; set; }

    [MaxLength(30)]
    public string Abbreviation { get; set; }

    [MaxLength(150)]
    public string Name { get; set; }

    public ICollection<Component> Components { get; set; } = new List<Component>();
}