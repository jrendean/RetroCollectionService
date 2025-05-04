
namespace RetroCollectionService.DataModels;

public class Computer
    : BasePart
{
    public ComputerTypes? Type { get; set; }

    public Battery? Battery { get; set; }

    public Cpu? Cpu { get; set; }

    public int CpuCount { get; set; } = 1;

    public List<Ram>? Ram { get; set; } 

    public List<OperatingSystem>? OperatingSystems { get; set; }

    public List<Drive>? Drives { get; set; }

    public Screen? Screen { get; set; }

    public Motherboard? Motherboard { get; set; }

    public List<ExpansionCard>? ExpansionCards { get; set; }

    public List<Connection>? Connections { get; set; }
}
