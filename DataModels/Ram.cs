
using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public class Ram
    : Component
{
    [Required]
    public int? Size { get; set; }

    [Required]
    public SizeTypes? SizeType { get; set; }

    public string? Speed { get; set; }

    [Required]
    public RamPackageTypes? RamPackageTypes{ get; set; }
}
