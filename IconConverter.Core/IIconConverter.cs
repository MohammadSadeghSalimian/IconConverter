namespace IconConverter.Core;

/// <summary>
/// Provides icon conversion functionality.
/// </summary>
public interface IIconConverter
{
    /// <summary>
    /// Converts a PNG image to an ICO file containing multiple icon sizes.
    /// </summary>
    /// <param name="inputPath">The path to the input PNG file.</param>
    /// <param name="outputPath">The path to the output ICO file.</param>
    /// <param name="iconSizes">A list of icon sizes (in pixels) to include in the ICO file.</param>
    void ConvertPngToIcon(string inputPath, string outputPath, List<int> iconSizes);
}