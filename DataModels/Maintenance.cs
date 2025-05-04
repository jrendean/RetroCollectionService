
namespace RetroCollectionService.DataModels;

public class Maintenance
{
    public bool? IsWorking { get; set; }

    public bool? Recapped { set; get; }

    public string? KnownIssues { get; set; }

    public string? Notes { get; set; }

    public string? BatteryState { get; set; }
}
