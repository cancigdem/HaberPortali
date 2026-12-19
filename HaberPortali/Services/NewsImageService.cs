namespace HaberPortali.Services
{
    public class NewsImageService
    {
        private const string Folder = "newsPhotos";
        private const long MaxSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IWebHostEnvironment _env;

        public NewsImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string? Validate(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return "Yalnızca JPG, PNG veya WEBP görsel yükleyebilirsiniz!";
            }
            if (file.Length == 0 || file.Length > MaxSize)
            {
                return "Görsel boyutu 5 MB'tan büyük veya boş olamaz!";
            }
            return null;
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            var folderPath = Path.Combine(_env.WebRootPath, Folder);
            Directory.CreateDirectory(folderPath);

            await using var stream = new FileStream(Path.Combine(folderPath, fileName), FileMode.CreateNew);
            await file.CopyToAsync(stream);
            return $"/{Folder}/{fileName}";
        }

        public void Delete(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !imagePath.StartsWith($"/{Folder}/"))
            {
                return;
            }
            var fullPath = Path.Combine(_env.WebRootPath, Folder, Path.GetFileName(imagePath));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
