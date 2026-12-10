using System.ComponentModel.DataAnnotations.Schema;

namespace GameDock.Domain
{
    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }

        // Author's display name, looked up from GameDockUsers. Not a column.
        [NotMapped]
        public string? UserName { get; set; }

        public Post(int postId, string title, string content, DateTime createdAt, int userId)
        {
            PostId = postId;
            Title = title;
            Content = content;
            CreatedAt = createdAt;
            UserId = userId;
        }
    }
}
