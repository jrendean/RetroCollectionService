using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public enum CpuSocketTypes
{
    Dip,

    [Display(Name = "Socket 1")]
    Socket1,

    [Display(Name = "Socket 2")]
    Socket2,

    [Display(Name = "Socket 3")]
    Socket3,

    [Display(Name = "Socket 4")]
    Socket4,

    [Display(Name = "Socket 5")]
    Socket5,

    [Display(Name = "Socket 6")]
    Socket6,

    [Display(Name = "Socket 7")]
    Socket7,

    [Display(Name = "Socket 8")]
    Socket8,

    [Display(Name = "Socket 370")]
    Socket370,

    Slot1,
}
