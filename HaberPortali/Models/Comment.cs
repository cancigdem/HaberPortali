namespace HaberPortali.Models
{
    public class Comment : BaseEntity
    {
        public string Text { get; set; } = string.Empty;

        public int NewsId { get; set; }
        public News? News { get; set; }

        public string UserId { get; set; } = string.Empty;
        public AppUser? User { get; set; }
    }
}
