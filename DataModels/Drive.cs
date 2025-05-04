
namespace RetroCollectionService.DataModels;

public class Drive
    : Component
{
    public DriveTypes? DriveType { get; set; }

    public DriveInterfaceTypes? Interface { get; set; }

    public double? Size { get; set; }

    public SizeTypes? SizeType { get; set; }
}
