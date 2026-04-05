using AMS.Model.Entities.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DataAccess.Data.Configurations.Mapping
{
    internal class SBUDepartmentMappingConfiguration : IEntityTypeConfiguration<SBUDepartmentMapping>
    {
        public void Configure(EntityTypeBuilder<SBUDepartmentMapping> builder)
        {
            builder.HasKey(e => new { e.UserId, e.DepartmentId });
        }
    }
}
