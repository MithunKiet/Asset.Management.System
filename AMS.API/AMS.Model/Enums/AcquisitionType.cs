using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Enums
{
    public enum AcquisitionType
    {
        [Display(Name = "Asset")]
        Asset = 1,

        [Display(Name = "Rent")]
        Rent = 2
    }
}
