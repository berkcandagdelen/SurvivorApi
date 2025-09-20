namespace SurvivorApi.Models;

public abstract class BaseEntity
{
    public DateTime CreateDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
}
