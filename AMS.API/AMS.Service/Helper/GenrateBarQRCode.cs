
using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp.Rendering;


namespace AMS.Service.Helper
{
    public class GenrateBarQRCode
    {
        public byte[] GenerateQRCodeWithLogo(string text, string logoPath)
        {
            using FileStream qrStream = new(logoPath, FileMode.Open, FileAccess.Read);

            var writer = new BarcodeWriter<SKBitmap>
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new EncodingOptions
                {
                    Width = 400,
                    Height = 400,
                    Margin = 0
                },
                Renderer = new SKBitmapRenderer() // Renderer for SkiaSharp
            };

            using var qrBitmap = writer.Write(text);

            // Load logo from the provided stream
            using var logoBitmap = SKBitmap.Decode(qrStream);
            if (logoBitmap == null)
                return null;

            // Calculate logo size (20% of QR code)
            int logoSize = qrBitmap.Width / 8;
            using var resizedLogo = new SKBitmap(logoSize, logoSize);

            // Resize the logo using SKSamplingOptions
            logoBitmap.ScalePixels(resizedLogo, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None));

            // Create a new canvas to draw QR code + logo
            using var combinedBitmap = new SKBitmap(qrBitmap.Width, qrBitmap.Height, true);
            using var canvas = new SKCanvas(combinedBitmap);
            canvas.Clear(SKColors.Transparent);

            // Draw the QR code first
            canvas.DrawBitmap(qrBitmap, 0, 0);

            // Calculate center position for the logo
            int x = (qrBitmap.Width - logoSize) / 2;
            int y = (qrBitmap.Height - logoSize) / 2;

            // Draw the resized logo in the center
            canvas.DrawBitmap(resizedLogo, x, y);

            // Convert to PNG byte array
            using var image = SKImage.FromBitmap(combinedBitmap);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }
    }
}
