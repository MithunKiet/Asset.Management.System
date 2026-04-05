using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Enums;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper
{
    public static class UserHelper
    {
        // 👉 Get User Warehouse Id
        public static int GetUserWarehouseId(ApplicationDbContext context, IdentityContextDto identity)
        {
            return context.UserWarehouseMappings
                .Where(w => w.UserId == identity.UserId)
                .Select(w => w.WarehouseId)
                .FirstOrDefault();
        }

        // 👉 Check if user is BLM
        public static bool IsBLM(UserDetailDto user)
        {
            return user?.Roles?.Contains(
                RoleNames.BLM.ToString(),
                StringComparer.OrdinalIgnoreCase
            ) ?? false;
        }


        // 👉 Generic role check (optional)
        public static bool HasRole(UserDetailDto user, string roleName)
        {
            return user?.Roles?.Contains(
                roleName,
                StringComparer.OrdinalIgnoreCase
            ) ?? false;
        }
    }


}
