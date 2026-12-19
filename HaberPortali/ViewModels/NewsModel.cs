using System.ComponentModel.DataAnnotations;

namespace HaberPortali.ViewModels
{
    public class NewsModel
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık Giriniz!")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olmalıdır!")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Özet")]
        [Required(ErrorMessage = "Özet Giriniz!")]
        [StringLength(300, ErrorMessage = "Özet en fazla 300 karakter olmalıdır!")]
        public string Summary { get; set; } = string.Empty;

        [Display(Name = "Haber Metni")]
        [Required(ErrorMessage = "Haber Metni Giriniz!")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Kategori")]
        [Range(1, int.MaxValue, ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        [Display(Name = "Son Dakika")]
        public bool IsBreaking { get; set; }

        [Display(Name = "Manşet")]
        public bool IsHeadline { get; set; }

        [Display(Name = "Yayında")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Görsel (JPG, PNG veya WEBP, en fazla 5 MB)")]
        public IFormFile? ImageFile { get; set; }

        public string? ImagePath { get; set; }
        public string? CategoryName { get; set; }
        public DateTime Created { get; set; }

        public string ImageUrl => string.IsNullOrEmpty(ImagePath) ? "/images/no-image.svg" : ImagePath;
    }
}
