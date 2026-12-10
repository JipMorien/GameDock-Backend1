using GameDock.DTO.Dtos;
using GameDock.DTO.Interfaces;
using GameDock.Shared.Mappers;

namespace GameDock.DAL.Repos
{
    public class PostDAL : IPostDAL
    {
        private readonly AppDbContext _context;

        public PostDAL(AppDbContext context)
        {
            _context = context;
        }

        public PostDto CreatePost(PostDto post)
        {
            if (post == null)
                throw new ArgumentNullException(nameof(post));
            
            var entity = PostMapper.FromPostDto(post);
            
            _context.Posts.Add(entity);
            _context.SaveChanges();

            entity.UserName = GetUserName(entity.UserId);
            return PostMapper.ToPostDto(entity);
        }

        public PostDto? ReadPost(int id)
        {
            var entity = _context.Posts.Find(id);

            if (entity == null)
                return null;

            entity.UserName = GetUserName(entity.UserId);
            return PostMapper.ToPostDto(entity);
        }

        private string? GetUserName(int userId)
        {
            return _context.GameDockUsers
                .Where(u => u.GameDockUserId == userId)
                .Select(u => u.UserName)
                .FirstOrDefault();
        }

        public void UpdatePost(PostDto post)
        {
            if (post == null)
                throw new ArgumentNullException(nameof(post));
            
            var existingEntity = _context.Posts.Find(post.PostId);
            if (existingEntity == null)
                throw new Exception($"Post {post.PostId} not found");
            
            existingEntity.Content = post.Content;
            existingEntity.Title = post.Title;
            existingEntity.UserId = post.UserId;
            existingEntity.PostId = post.PostId;
            existingEntity.CreatedAt = post.CreatedAt;
            
            _context.SaveChanges();
        }

        public void DeletePost(int id)
        {
            var entity = _context.Posts.Find(id);
            if  (entity == null)   
                throw new Exception($"Post {id} not found");
            
            _context.Posts.Remove(entity);
            _context.SaveChanges();
        }

        public List<PostDto> GetAllPosts()
        {
            // Left join so a post whose user was deleted still shows up (without a name).
            var rows = (from post in _context.Posts
                        join user in _context.GameDockUsers
                            on post.UserId equals user.GameDockUserId into users
                        from user in users.DefaultIfEmpty()
                        select new { Post = post, UserName = user != null ? user.UserName : null })
                .ToList();

            return rows.Select(row =>
            {
                row.Post.UserName = row.UserName;
                return PostMapper.ToPostDto(row.Post);
            }).ToList();
        }
    }
}

