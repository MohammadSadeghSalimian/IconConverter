using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace IconConverter.Core
{
    // Interface for image resizing to allow for easier testing and mocking
    /// <summary>
    /// Implements high-quality image resizing and padding.
    /// </summary>
    public class ImageResizer : IImageResizer
    {
        /// <inheritdoc/>
        public Bitmap ResizeAndPad(Bitmap image, int size)
        {
            // Calculate the new size to maintain the aspect ratio
            float aspectRatio = (float)image.Width / image.Height;
            int newWidth, newHeight;

            if (image.Width > image.Height)
            {
                newWidth = size;
                newHeight = Math.Max(1, (int)Math.Round(size / aspectRatio));
            }
            else
            {
                newHeight = size;
                newWidth = Math.Max(1, (int)Math.Round(size * aspectRatio));
            }

            // Use high-quality resizing and dispose resizedImage properly
            using var resizedImage = new Bitmap(newWidth, newHeight);
            using (var graphics = Graphics.FromImage(resizedImage))
            {
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                graphics.Clear(Color.Transparent);
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }

            // Create a new image with a transparent background
            var paddedImage = new Bitmap(size, size);
            using (var g = Graphics.FromImage(paddedImage))
            {
                g.Clear(Color.Transparent);
                // Center the resized image on the background
                int xOffset = (size - newWidth) / 2;
                int yOffset = (size - newHeight) / 2;
                g.DrawImage(resizedImage, xOffset, yOffset, newWidth, newHeight);
            }

            return paddedImage;
        }
    }
}
