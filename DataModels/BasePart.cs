
using System.ComponentModel.DataAnnotations.Schema;

namespace RetroCollectionService.DataModels;

public abstract class BasePart
    : BaseEntity
{
    public string? Manufacturer { get; set; }

    public string? Model { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public DateTime? DiscontinuedDate { get; set; }

    public Maintenance? Maintenance { get; set; }

    public List<string>? Links { get; set; }

    public List<Photo>? Photos { get; set; }
}
