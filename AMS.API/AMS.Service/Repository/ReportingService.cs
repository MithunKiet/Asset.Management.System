using AMS.DataAccess.Data;
using AMS.Model.Dto.ViewDto;
using AMS.Service.IRepository;
using Microsoft.Extensions.Configuration;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AMS.Service.Helper;
using AMS.Service.Reports;

namespace AMS.Service.Repository
{
    public class ReportingService(AssetInfo assetReport) : IReportingService
    {
        
        private readonly AssetInfo _assetReport = assetReport;

        public async Task<byte[]> GenerateAssetInfoPdfAsync(string referer, int assetId, string projectRoot)
        {
            return await _assetReport.GeneratePdfAsync(referer,assetId, projectRoot);
        }
        






    }
}
