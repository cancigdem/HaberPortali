namespace HaberPortali.ViewModels
{
    public class HomeModel
    {
        public List<NewsModel> Headlines { get; set; } = new();
        public List<NewsModel> Latest { get; set; } = new();
        public List<NewsModel> Breaking { get; set; } = new();
        public List<CategorySectionModel> Sections { get; set; } = new();
    }

    public class CategorySectionModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public List<NewsModel> News { get; set; } = new();
    }

    public class NewsListModel
    {
        public string Title { get; set; } = string.Empty;
        public string? Subtitle { get; set; }
        public string EmptyMessage { get; set; } = "Bu bölümde henüz haber bulunmuyor.";
        public List<NewsModel> News { get; set; } = new();
    }

    public class NewsDetailModel
    {
        public NewsModel News { get; set; } = new();
        public List<NewsModel> Related { get; set; } = new();
        public List<CommentModel> Comments { get; set; } = new();
    }

    public class DashboardModel
    {
        public int TotalNews { get; set; }
        public int ActiveNews { get; set; }
        public int BreakingNews { get; set; }
        public int CategoryCount { get; set; }
        public int UserCount { get; set; }
        public int PendingComments { get; set; }
        public List<NewsModel> Latest { get; set; } = new();
    }
}
