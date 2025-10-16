namespace MyBlogApplication.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;

        //Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<Comments> Comments { get; set; }
    }
}
