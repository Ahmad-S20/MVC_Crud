using e_commerce.Models;

namespace e_commerce.Services
{
    public class ImageService //helper class
    {
        private string _imageFolderPath;
        public ImageService()
        {
            _imageFolderPath = Path.Combine(Directory.GetCurrentDirectory() + @"\wwwroot\images\");
        }
        public string UploadImage(IFormFile image)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(_imageFolderPath + fileName);
            using (var stream = System.IO.File.Create(filePath))
            {
                image.CopyTo(stream);
            }
            return fileName;
        }
        public bool DeleteImage(string fileName)
        {
            var fullPath = Path.Combine(_imageFolderPath, fileName);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return true;
            }
            else
                return false;
        }
    }
}
