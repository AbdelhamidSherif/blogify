using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Blog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Services
{
    public class ReactionService(BlogDbContext dbContext)
    {

        public async Task ReactAsync(int userId, int postId, ReactionKind kind, CancellationToken cancellationToken = default)
        {
            if (!Enum.IsDefined(typeof(ReactionKind), kind))
                return;

            var userExists = await dbContext.Users.AnyAsync(u => u.Id == userId, cancellationToken);

            var postExists = await dbContext.Posts.AnyAsync(p => p.Id == postId, cancellationToken);

            if (!userExists || !postExists)
                throw new ArgumentException("User or Post not found.");

            var reaction = await dbContext.Reactions.FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId, cancellationToken);

            if (reaction is null)
            {
                await dbContext.Reactions.AddAsync(new Reaction
                {
                    UserId = userId,
                    PostId = postId,
                    Kind = kind,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else if(reaction.Kind!=kind)
            {
                reaction.Kind = kind;
                reaction.CreatedAt= DateTime.UtcNow;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

}
