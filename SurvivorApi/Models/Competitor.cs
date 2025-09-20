using System.ComponentModel.DataAnnotations;

namespace SurvivorApi.Models;

public class Competitor : BaseEntity
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string FirstName { get; set; } = null!;

    [Required, StringLength(30)]
    public string LastName { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
