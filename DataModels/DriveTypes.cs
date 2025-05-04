using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public enum DriveTypes
{
    [Display(Name = "8\" Floppy")]
    Floppy8,

    [Display(Name = "5.25\" Floppy")]
    Floppy525,

    [Display(Name = "3.5\" Floppy")]
    Floppy35,

    [Display(Name = "Hard Drive")]
    HardDrive,

    [Display(Name = "Compact Flash")]
    CompactFlash,

    [Display(Name = "SD Card")]
    SDCard,

    SSD,

    CDROM,
    
    CDRW,

    DVD,

    DVDRW,

    Zip,

    Tape,
}
