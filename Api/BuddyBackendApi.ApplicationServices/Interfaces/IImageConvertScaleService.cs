namespace BuddyBackendApi.ApplicationServices.Interfaces;

public interface IImageConvertScaleService
{
    /// <summary>
    /// Converts the image to the target format and scales it to max. width * height
    /// maintaining the aspect ratio.
    /// </summary>
    /// <param name="inputImage">Input image stream</param>
    /// <param name="width">Target width (max)</param>
    /// <param name="height">Target height (max)</param>
    /// <returns>Output image data and mime type</returns>
    (Stream, string) ConvertAndScale(Stream inputImage, int width, int height);
}
