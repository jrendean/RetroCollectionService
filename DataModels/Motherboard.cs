
namespace RetroCollectionService.DataModels;

public class Motherboard
    : Component
{
    public CpuSocketTypes? Socket { get; set; }

    public bool MathCoprocessor { get; set; }

    public string? Chipset { get; set; }

    public Dictionary<RamPackageTypes, int>? MemorySlots { get; set; }

    public Dictionary<ExpansionInterfaceTypes, int>? ExpansionSlots { get; set; }

    public Battery? Battery { get; set; }
}
