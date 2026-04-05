using AMS.DataAccess.Data;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class OwnershipServices(ApplicationDbContext context) : IOwnershipServices
    {
        private readonly ApplicationDbContext _context = context;
        public async Task<Response<List<OwnershipDto>>> GetOwnershipAsync()
        {

            var types = await _context.OwnershipMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new OwnershipDto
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
                ? $"Number of record(s) found: {count}"
                : "No record found.";

            return new Response<List<OwnershipDto>>(types, count > 0, message);
        }
    }
}
