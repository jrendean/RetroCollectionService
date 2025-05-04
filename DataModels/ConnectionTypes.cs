
using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public enum ConnectionTypes
{
    Unknown,

    Keyboard,

    Serial,

    Parallel,

    Joystick,

    [Display(Name = "PS/2")]
    PS2,

    VGA,

    DVI,

    HDMI,

    DisplayPort,

    SVideo,

    Composite,

    AudioIn,

    AudioOut,

    SPDIF,

    Ethernet,

    Telephone,

    PCMCIA,

    ADB,

    FireWire,

    ThunderBolt,

    SCSI,

    USB1,

    USB2,

    USB3,

    USB4,
}
