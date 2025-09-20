using System.ComponentModel.DataAnnotations;

namespace SurvivorApi.Models;

public class Category : BaseEntity
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = null!;

    public ICollection<Competitor> Competitors { get; set; } = new List<Competitor>();
}
