using System.Drawing;

namespace IconConverter.Core;

/// <summary>
/// Provides image resizing and padding functionality.
/// </summary>
public interface IImageResizer
{
    /// <summary>
    /// Resizes the given image to the specified size, maintaining aspect ratio and padding with transparency as needed.
    /// </summary>
    /// <param name="image">The source bitmap image.</param>
    /// <param name="size">The target width and height in pixels.</param>
    /// <returns>A new <see cref="Bitmap"/> of the specified size with the image centered and padded.</returns>
    Bitmap ResizeAndPad(Bitmap image, int size);
}