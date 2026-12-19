using System.ComponentModel.DataAnnotations;

namespace HaberPortali.ViewModels
{
    public class ProfileModel
    {
        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı Adı 3-50 karakter olmalıdır!")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        [StringLength(100, ErrorMessage = "Adı Soyadı en fazla 100 karakter olmalıdır!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta adresi giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Mevcut Parola")]
        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [Display(Name = "Yeni Parola")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [Display(Name = "Yeni Parola Tekrar")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Parolalar aynı değil!")]
        public string? NewPasswordConfirm { get; set; }

        public List<string> Roles { get; set; } = new();
    }
}
