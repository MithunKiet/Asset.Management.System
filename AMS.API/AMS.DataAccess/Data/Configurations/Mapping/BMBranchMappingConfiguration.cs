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
    public class BMBranchMappingConfiguration : IEntityTypeConfiguration<BMBranchMapping>
    {
        public void Configure(EntityTypeBuilder<BMBranchMapping> builder)
        {
            builder.HasKey(e => new { e.UserId, e.BranchId });
        }
    }
}
