
namespace RetroCollectionService.DataModels;

public class Cpu
    : Component
{
    public double? Speed { get; set; }

    public SpeedTypes? SpeedType { get; set; }

    public byte Bits { get; set; }
}
