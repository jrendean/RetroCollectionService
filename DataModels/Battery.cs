
namespace RetroCollectionService.DataModels;

public class Battery
{
    public string? Size { get; set; }

    public string? Type { get; set; }

    public bool IsWorking { get; set; }

    public bool WasRemoved { get; set; }

    public bool WasReplaced { get; set; }
}
