
using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public enum ExpansionInterfaceTypes
{
    Unknown,
    
    [Display(Name = "ISA 8-bit")]
    ISA8,

    [Display(Name = "ISA 16-bit")]
    ISA16,

    VLB,

    PCI,

    PCIE,

    AGP,

    PCMCIA,
}
