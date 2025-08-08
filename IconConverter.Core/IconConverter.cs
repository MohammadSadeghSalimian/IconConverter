using System.Drawing;
using Microsoft.Extensions.Logging;

namespace IconConverter.Core;

/// <summary>
/// Implements PNG to ICO conversion with support for multiple icon sizes.
/// </summary>
/// <param name="logger">The logger instance for logging information and errors.</param>
/// <param name="imageResizer">The image resizer used for resizing and padding images.</param>
public class IconConverter(ILogger<IconConverter> logger, IImageResizer imageResizer) : IIconConverter
{
    /// <inheritdoc/>
    public void ConvertPngToIcon(string inputPath, string outputPath, List<int> iconSizes)
    {
        try
        {
            // Open the PNG image
            using var image = new Bitmap(inputPath);

            // Preallocate list capacity for performance
            var iconCount = iconSizes.Count;
            var iconImageData = new List<byte[]>(iconCount);

            // Reuse a single MemoryStream to reduce allocations
            using var ms = new MemoryStream(4 * 1024 * 1024); // 1MB initial capacity, adjust as needed

            foreach (var iconSize in iconSizes)
            {
                using var resizedImage = imageResizer.ResizeAndPad(image, iconSize);
                ms.SetLength(0); // Reset stream for reuse
                resizedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                // Copy to array immediately to avoid holding onto large MemoryStream buffer
                iconImageData.Add(ms.ToArray());
            }

            // Write ICO file manually
            using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
            using (var bw = new BinaryWriter(fs))
            {
                // ICONDIR header
                bw.Write((short)0); // Reserved
                bw.Write((short)1); // Type: 1 = icon
                bw.Write((short)iconImageData.Count); // Count

                var offset = 6 + (16 * iconImageData.Count);
                for (var i = 0; i < iconImageData.Count; i++)
                {
                    var size = iconSizes[i];
                    var img = iconImageData[i];
                    bw.Write((byte)(size >= 256 ? 0 : size)); // Width
                    bw.Write((byte)(size >= 256 ? 0 : size)); // Height
                    bw.Write((byte)0); // Color count
                    bw.Write((byte)0); // Reserved
                    bw.Write((short)1); // Color planes
                    bw.Write((short)32); // Bits per pixel
                    bw.Write(img.Length); // Image size
                    bw.Write(offset); // Offset
                    offset += img.Length;
                }

                // Write image data
                foreach (var img in iconImageData)
                {
                    bw.Write(img);
                }
            }

            logger.LogInformation($"Conversion successful: {inputPath} converted to {outputPath}");
        }
        catch (Exception e)
        {
            logger.LogError($"Error: {e.Message}");
            throw;
        }
    }
}