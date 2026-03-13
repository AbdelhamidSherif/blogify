
using Blog.Application.DTOs;
using Blog.Domain.Entities;
using Blog.Infrastructure.Persistence;
using Bogus.Extensions.Portugal;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net.Mime;
using System.Text;
using System.Text.RegularExpressions;

namespace Blog.Application.Services;

public class CommentService(BlogDbContext dbContext)
{
    public async Task<int> AddCommentAsync(int userId, int postId, string content, CancellationToken cancellationToken = default)
    {

        //It has a custom message
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Comment cannot be empty.", nameof(content));

        //Another way to check but not has a→ Custom Message
        //ArgumentException.ThrowIfNullOrWhiteSpace(content, nameof(content));

        if (!await dbContext.Posts.AnyAsync(p => p.Id == postId, cancellationToken))
            throw new ArgumentException("Post not found.");

        if (!await dbContext.Users.AnyAsync(u => u.Id == userId, cancellationToken))
            throw new ArgumentException("User not found.");

        var comment = new Comment
        {
            UserId = userId,
            PostId = postId,
            Content = content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await dbContext.Comments.AddAsync(comment, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return comment.Id;
    }

    public async Task<IReadOnlyList<CommentDto>> GetLatestCommentsAsync(int postId, int sinceHours = 24, int take = 20, CancellationToken cancellationToken = default)
    {


        if (take <= 0)
            take = 20;

        if (sinceHours <= 0)
            sinceHours = 24;

        var since = DateTime.UtcNow.AddHours(-sinceHours);

        var query = dbContext
            .Comments
            .AsNoTracking()
            .Where(c => c.PostId == postId && c.CreatedAt >= since)
            .OrderByDescending(c => c.CreatedAt)
            .Take(take)
            .Select(c => new CommentDto
            {
                //Author = c.User != null ? c.User.UserName : string.Empty

                //!→ To prevent the worning
                Author = c.User!.UserName, //Not exist N+1 problem
                Content = c.Content,
                CreatedAt=c.CreatedAt
            });

        return await query.ToListAsync(cancellationToken);

    }

}