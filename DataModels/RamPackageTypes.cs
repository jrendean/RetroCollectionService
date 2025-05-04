
using System.ComponentModel.DataAnnotations;

namespace RetroCollectionService.DataModels;

public enum RamPackageTypes
{
    Unknown,

    DIP,

    SIPP,

    [Display(Name = "30-pin SIMM")]
    SIMM30,

    [Display(Name = "72-pin SIMM")]
    SIMM72,

    [Display(Name = "SDR DIMM")]
    DIMMSDR,

    [Display(Name = "DDR DIMM")]
    DIMMDDR,

    [Display(Name = "DDR2 DIMM")]
    DIMMDDR2,

    [Display(Name = "DDR3 DIMM")]
    DIMMDDR3,

    [Display(Name = "DDR4 DIMM")]
    DIMMDDR4,

    [Display(Name = "SO-DIMM")]
    SODIMM,

    Onboard,
}
