using BuddyBackendApi.ApplicationServices.Interfaces;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace Patenmatch.Infrastructure.ImageSharp;

public class ImageSharpConvertScaleService : IImageConvertScaleService
{
    public (Stream, string) ConvertAndScale(Stream inputImage, int width, int height)
    {
        using var image = Image.Load(inputImage);
        image.Mutate(x => x.Resize(new ResizeOptions()
        {
            Size = new Size(width, height),
            Mode = ResizeMode.Max,
        }));

        var outputStream = new MemoryStream();
        image.SaveAsWebp(outputStream);
        outputStream.Seek(0, SeekOrigin.Begin);
        return (outputStream, "image/webp");
    }
}
