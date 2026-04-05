using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IReportingService
    {
        Task<byte[]> GenerateAssetInfoPdfAsync(string referer, int assetId, string projectRoot);
    }
}
