using Blog.Application.DTOs;
using Blog.Domain.Entities;
using Blog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Services
{
    public class PostService(BlogDbContext dbContext)
    {

        public async Task<int> CreatePostAsync(CreatePostDto newPost, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(newPost.Content))
                throw new ArgumentException("Contant cannot be empty.", nameof(newPost.Content));

            var userExists = await dbContext.Users.AnyAsync(u => u.Id == newPost.UserId, cancellationToken);

            if (!userExists)
                throw new InvalidOperationException("Author not found.");

            //Manual Mapping, We can make an auto Mapping by tools like AutoMapper or Mapster or whatever
            var post = new Post
            {
                UserId = newPost.UserId,
                Content = newPost.Content.Trim(),
                CreatedAt = DateTime.UtcNow,
            };

            await dbContext.Posts.AddAsync(post, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return post.Id;
        }


        public async Task SoftDeletePostAsync(int postId, CancellationToken cancellationToken = default)
        {
            //This line produce an compile error, because FindAsync does NOT accept a lambda expression.
            //var post = await dbContext.Posts.FindAsync(p=>p.Id == postId, cancellationToken);

            //but this version is correct
            var post = await dbContext.Posts.FindAsync(postId, cancellationToken);

            //var post = await dbContext.Posts.FirstOrDefaultAsync(p=>p.Id == postId, cancellationToken);

            if (post is null || post.IsDeleted)
                return;

            post.IsDeleted = true;
            await dbContext.SaveChangesAsync(cancellationToken);
        }


        public async Task RestorePostAsync(int postId, CancellationToken cancellationToken = default)
        {

            //Filter in C# after query, Filter in memory only if filtering logic cannot be expressed in SQL
            /*
            var post = await dbContext
                .Posts
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == postId, cancellationToken);

            if (post is null || !post.IsDeleted)
                return;

            post.IsDeleted = false;
            await dbContext.SaveChangesAsync(cancellationToken);
             */

            // This code is better becuase Filter in database whenever possible → best performance
            var post = await dbContext
                .Posts
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.IsDeleted && p.Id == postId, cancellationToken);

            if (post is null)
                return;

            post.IsDeleted = false;
            await dbContext.SaveChangesAsync(cancellationToken);
        }


        public async Task<IReadOnlyList<FeedItemDto>> GetHomeFeedAsync(int userId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            if (page <= 0) page = 1;

            if (pageSize <= 0) pageSize = 10;

            var followees = dbContext
                .Follows
                .Where(f => f.FolloweeId == userId)
                .Select(f => f.FolloweeId);

            var skip = (page - 1) * pageSize;

            var feedQuery = dbContext
                .Posts
                .AsNoTracking()
                .Where(p => followees.Contains(p.UserId))
                .OrderByDescending(p => p.CreatedAt)
                .Skip(skip)
                .Take(pageSize) 
                .Select(p => new FeedItemDto
                {
                    PostId = p.Id,
                    //Author = p.User != null ? p.User.UserName : string.Empty,
                    Author = p.User!.UserName ?? string.Empty,
                    Content = p.Content ?? string.Empty,
                    CreatedAt = p.CreatedAt,

                    //These three lines will definitely produce an N+1 problem
                    /*LikeCount = p.Reactions.Count,
                    CommentCount = p.Comments.Count,
                    YouLiked = p.Reactions.Any(r => r.UserId == userId)*/

                    //We can solve them by 
                    LikeCount = dbContext.Reactions.Count(r => r.PostId == p.Id),
                    CommentCount = dbContext.Comments.Count(c => c.PostId == p.Id),
                    YouLiked = dbContext.Reactions.Any(r => r.PostId == p.Id && r.UserId == userId),
                });

            return await feedQuery.ToListAsync(cancellationToken);
        }
    }
}
