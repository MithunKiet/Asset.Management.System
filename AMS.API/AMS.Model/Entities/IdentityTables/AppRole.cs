using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.IdentityTables
{
    public class AppRole : IdentityRole<int>
    {
         
        public ICollection<AppUserRole> UserRoles { get; set; }
        public int DisplayOrder { get; set; }
    }
}
