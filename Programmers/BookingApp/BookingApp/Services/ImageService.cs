using BookingApp.Interfaces;

namespace BookingApp.Services
{
    public class ImageService:IImageService
    {
        private readonly IWebHostEnvironment environment;
        private string imagesPath;

        public ImageService(IWebHostEnvironment environment)
        {
            this.environment = environment;
            imagesPath = Path.Combine(environment.WebRootPath, "images", "listings");
            Directory.CreateDirectory(imagesPath);
        }

        public string? SaveImage(IFormFile image)
        {
            string[] types = image.ContentType.Split('/');
            if (types.Length != 2 || types[0] != "image")
            {
                return null;
            }
            string ext = types[1];

            string fileName = $"{Guid.NewGuid().ToString()}.{ext}";
            string filePath = Path.Combine(imagesPath, fileName);

            using (var stream = File.OpenWrite(filePath))
            {
                image.CopyTo(stream);
            }

            return $"images/listings/{fileName}";
        }
    }
}
