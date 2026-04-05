using AMS.DataAccess.Data;
using AMS.Model.Dto.MappingDto;
using AMS.Model.Entities.Mapping;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AMS.Service.Repository
{
    public class MappingService(ApplicationDbContext context, IConfiguration config) : IMappingService
    {
        private readonly IConfiguration _config = config;
        private readonly ApplicationDbContext _context = context;

        public async Task<Response<AssetBrandMapping>> UpsertAssetBrandMappingAsync(AssetBrandRequestDto assetBrandRequest)
        {
            if (assetBrandRequest is null)
                return new Response<AssetBrandMapping>(null, false, "Invalid request: brand asset request cannot be null.");

            var existingMapping = await _context.AssetBrandMapping
                .AsNoTracking()
                .FirstOrDefaultAsync(ab => ab.AssetId == assetBrandRequest.AssetId && ab.BrandId == assetBrandRequest.BrandId);

            if (existingMapping is not null)
                return new Response<AssetBrandMapping>(existingMapping, false, "asset has already been mapped to selected brand");

            var newMapping = new AssetBrandMapping { AssetId = assetBrandRequest.AssetId, BrandId = assetBrandRequest.BrandId };
            await _context.AssetBrandMapping.AddAsync(newMapping);
            await _context.SaveChangesAsync();

            return new Response<AssetBrandMapping>(newMapping, true, "The brand asset mapping has been created successfully.");
        }

    }
}
