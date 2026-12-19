namespace HaberPortali.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public List<News> News { get; set; } = new();
    }
}
