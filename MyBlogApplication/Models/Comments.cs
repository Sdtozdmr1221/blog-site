namespace MyBlogApplication.Models
{
    public class Comments
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string Author { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Foreign Key
        public int PostId { get; set; }
        public BlogPost post { get; set; }
    }
}
