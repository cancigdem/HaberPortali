namespace HaberPortali.Models
{
    public class News : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public bool IsBreaking { get; set; }
        public bool IsHeadline { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
