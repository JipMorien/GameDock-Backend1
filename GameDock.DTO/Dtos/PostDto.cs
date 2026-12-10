namespace GameDock.DTO.Dtos
{
    public class PostDto
    {
        public int PostId { get; set; }
        public required string Title { get; set; }
        public required string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }

        // Filled in by the server when reading posts; ignored on create/update.
        public string? UserName { get; set; }
    }
}

