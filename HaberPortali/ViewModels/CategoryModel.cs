using System.ComponentModel.DataAnnotations;

namespace HaberPortali.ViewModels
{
    public class CategoryModel
    {
        public int Id { get; set; }

        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        [StringLength(50, ErrorMessage = "Kategori Adı en fazla 50 karakter olmalıdır!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public int NewsCount { get; set; }
    }
}
