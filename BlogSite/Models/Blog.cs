namespace BlogSite.Models
{
    public class Blog
    {
        public int Id { get; set; }
        public string? BlogName { get; set; }
        public string? Category { get; set; }
        public string? Article { get; set; }
        public string? AuthorName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}