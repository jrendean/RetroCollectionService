
using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public enum DriveInterfaceTypes
{
    Unknown,

    Floppy,
    
    MFM,

    IDE,

    EIDE,

    SCSI,

    SATA,

    [Display(Name = "mSATA")]
    MSATA,

    NVME,
}
