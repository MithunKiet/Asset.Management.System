using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Enums
{

    public enum OwnershipType
    {
        [Display(Name = "HIL")]
        HaierIndiaLimited = 1,

        [Display(Name = "NON-HIL")]
        NonHaier = 2,

        [Display(Name = "CFA")]
        CarryingAndForwardingAgent = 3
    }
}
