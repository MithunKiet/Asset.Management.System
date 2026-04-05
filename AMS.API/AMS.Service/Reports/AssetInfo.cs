using AMS.DataAccess.Data;
using AMS.Model.Dto.ViewDto;
using AMS.Service.Helper;
using AMS.Service.Helper.resource;
using AMS.Service.IRepository;
using Microsoft.Extensions.Configuration;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Web;


namespace AMS.Service.Reports
{
    public class AssetInfo(IInventoryService inventoryService, ApplicationDbContext context,
          IConfiguration config, GenrateBarQRCode genrateQRCode)
    {
        private readonly IConfiguration _config = config;
        private readonly ApplicationDbContext _context = context;
        private readonly IInventoryService _inventoryService = inventoryService;
        private readonly GenrateBarQRCode _genrateQRCode = genrateQRCode;

     
        public async Task<byte[]> GeneratePdfAsync(string referer, int assetId, string projectRoot)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            // Fetch asset inventory
            var assetInventoryResult = await _inventoryService.GetAssetInventoryByIdAsync(assetId);
            var assetInventory = assetInventoryResult?.Data;
            if (assetInventory == null)
                throw new Exception("Asset inventory not found.");

            // Paths for logo and QR
            string logoPath = Path.Combine(projectRoot, "assets", "media", "haierlogo.jpg");
            string qrLogoPath = Path.Combine(projectRoot, "assets", "media", "qrlogo.jpg");

            // Generate secure approval URL
            string approvalPath = LocalizationService.GetLocalizedString("assetInfoPath");
            string encryptedId = AesEncryption.Encrypt(assetId.ToString());
            string encodedId = HttpUtility.UrlEncode(encryptedId);
            string approvalUrl = $"{referer}{approvalPath}{encodedId}";

            // Read image and QR code
            byte[] logoBytes = await File.ReadAllBytesAsync(logoPath);
            byte[] qrCodeBytes = _genrateQRCode.GenerateQRCodeWithLogo(approvalUrl, qrLogoPath);

            // Build and return PDF document
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);

                    page.Content()
                        .Border(1)
                        .BorderColor(ColorsExtention.Grey.Lighten6)
                        .Padding(10)
                        .Column(col =>
                        {
                            col.Item().Element(c => ComposeHeader(c, assetInventory, logoBytes, qrCodeBytes));
                            col.Item().PaddingVertical(50).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                            col.Item().Element(c => ComposeContent(c, assetInventory));
                            col.Item().PaddingTop(360).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                            col.Item().Element(ComposeFooter);
                        });
                });
            });

            return document.GeneratePdf();
        }

        void ComposeHeader(IContainer container, ViewAssetInventoryDto assetInventory, byte[] logoBytes, byte[] qrCodeBytes)
        {
            container.Row(row =>
            {
                // Logo on the left
                row.ConstantItem(100).Height(100)
                    .Image(logoBytes)
                    .FitArea();

                row.RelativeItem(); // Empty space in the middle for balance

                // QR Code and Purchase Date in a vertical column layout
                row.ConstantItem(120).Height(120)
                    .Column(col =>
                    {

                        col.Item().PaddingVertical(3)
                        .Text("Pur. Date: " + assetInventory.PurchaseDate.ToString("dd-MMM-yyyy"))
                        .FontSize(9);

                        col.Item()
                            //.Border(1)  // Adds a border
                            //.BorderColor(Colors.Black) // Sets the border color
                            //.Padding(2) // Adds some space inside the border
                            .Image(qrCodeBytes)
                            .FitArea();
                    });
            });
        }


        void ComposeContent(IContainer container, ViewAssetInventoryDto asset)
        {
            container.PaddingVertical(10).Column(column =>
            {
                column.Item().Row(row =>
                {
                    // Left Column: Asset Information
                    float paddingVertical = 3;
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().PaddingVertical(paddingVertical).Text("ASSET INFORMATION").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(12);
                        col.Item().PaddingVertical(paddingVertical).Text($"{asset.AssetType} - {asset.Model}").FontColor(ColorsExtention.Grey.Lighten6).SemiBold().FontSize(14);

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("ASSET CODE: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span(asset.AdminAssetCode).FontSize(10);
                        });

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("IT ASSET CODE: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span(asset.DepartmentAssetCode).FontSize(10);
                        });

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("SERIAL NO: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span(asset.SerialNumber).FontSize(10);
                        });

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("ASSET CONDITION: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span(asset.AssetCondition).FontSize(10);
                        });

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("SAP CODE: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span($"#{asset.SAPCode}").FontSize(10);
                        });
                    });

                    // Right Column: Branch Details (Aligned in Same Row)
                    row.RelativeItem().AlignRight().Column(col =>
                    {
                        col.Item().PaddingVertical(paddingVertical).Text("BRANCH DETAILS").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(12);

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("DIVISION/BRANCH NAME: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span(asset.Branch).FontSize(10);
                        });

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("CUSTODIAN/DEPARTMENT: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span(asset.ReturnedToUser + "/" + asset.Department).FontSize(10);
                        });

                        col.Item().PaddingVertical(paddingVertical).Text(text =>
                        {
                            text.Span("CONTACT NO: ").FontColor(ColorsExtention.Grey.Lighten6).Bold().FontSize(10);
                            text.Span(asset.ContactNumber ?? "N/A").FontSize(10);
                        });
                    });
                });
            });
        }

        void ComposeFooter(IContainer container)
        {
            container
                .Background(Colors.Grey.Darken3) // Dark background
                .PaddingVertical(10) // Adjusted padding for visibility
                .PaddingHorizontal(30)
                .AlignCenter() // Ensures the text is centered
                .Row(row =>
                {
                    row.RelativeItem()
                        .AlignCenter() // Centers the content horizontally
                        .Text(text =>
                        {
                            text.Span("Powered By ").FontSize(10).FontColor(Colors.White);
                            text.Span("Haier India IT").FontSize(16).SemiBold().FontColor(Colors.White);
                        });
                });
        }

    }
}
