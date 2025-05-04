
using System.ComponentModel.DataAnnotations.Schema;

namespace RetroCollectionService.DataModels;

public abstract class BaseEntity
{
    public BaseEntity()
    {
        ObjectType = this.GetType().Name;
    }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    public string ObjectType { get; init; }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public DateTime Created { get; } = DateTime.Now;

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime Updated { get; } = DateTime.Now;
}
