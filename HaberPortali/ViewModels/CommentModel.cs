using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace HaberPortali.ViewModels
{
    public class CommentModel
    {
        public int Id { get; set; }
        public int NewsId { get; set; }

        [Display(Name = "Yorumunuz")]
        [Required(ErrorMessage = "Yorum Giriniz!")]
        [StringLength(1000, MinimumLength = 3, ErrorMessage = "Yorum 3-1000 karakter olmalıdır!")]
        public string Text { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public DateTime Created { get; set; }
        [ValidateNever] public string UserFullName { get; set; } = string.Empty;
        [ValidateNever] public string UserName { get; set; } = string.Empty;
        [ValidateNever] public string NewsTitle { get; set; } = string.Empty;
    }
}
