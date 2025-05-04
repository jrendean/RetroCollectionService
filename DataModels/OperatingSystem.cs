
using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public class OperatingSystem
{
    [Required]
    public string? Manufacturer { get; set; }

    public string? Name { get; set; }

    public string? Version { get; set; }

    public List<string>? Links { get; set; }
}
