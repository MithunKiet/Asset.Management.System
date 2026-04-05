using AMS.DataAccess.Data;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AMS.Service.Repository
{
    public class TypeService(ApplicationDbContext context) : ITypeService
    {
        private readonly ApplicationDbContext _context = context;
        public async Task<Response<List<TypeDto>>> GetTypesAsync()
        {

            var types = await _context.TypeMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new TypeDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).ToListAsync();
            
            var count = types.Count;
            var message = count > 0
                ? $"Number of types(s) found: {count}"
                : "No assets found.";

            return new Response<List<TypeDto>>(types, count > 0, message);
        }
    }
}
