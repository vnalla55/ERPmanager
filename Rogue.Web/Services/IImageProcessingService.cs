using SkiaSharp;

namespace Rogue.Web.Services
{
    /// <summary>
    /// Interface for image processing operations used in OCR preprocessing.
    /// </summary>
    /// <remarks>
    /// This service provides cross-platform image manipulation capabilities
    /// using SkiaSharp, replacing the deprecated System.Drawing.Common library.
    /// Used primarily for invoice/bill OCR preprocessing in the Bills module.
    /// </remarks>
    public interface IImageProcessingService
    {
        /// <summary>
        /// Converts a color image to grayscale.
        /// </summary>
        /// <param name="image">The source image to convert</param>
        /// <returns>A grayscale version of the input image</returns>
        /// <remarks>
        /// Uses the standard luminosity formula: Gray = R*0.3 + G*0.59 + B*0.11
        /// This formula accounts for human eye sensitivity to different colors.
        /// </remarks>
        SKBitmap Grayscale(SKBitmap image);

        /// <summary>
        /// Applies a threshold filter to convert a grayscale image to binary (black/white).
        /// </summary>
        /// <param name="image">The grayscale image to threshold</param>
        /// <param name="thresholdValue">The threshold value (0-255). Pixels above this value become white, below become black.</param>
        /// <returns>A binary (black and white) version of the input image</returns>
        /// <remarks>
        /// Default threshold value is 100. This is commonly used for image binarization
        /// to simplify OCR processing by reducing images to pure black and white.
        /// </remarks>
        SKBitmap Threshold(SKBitmap image, int thresholdValue = 100);
    }
}
