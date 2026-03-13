using Blog.Domain.Entities;
using Blog.Domain.ValueObjects;
using Blog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Application.Services
{
    public class UserService(BlogDbContext dbContext)
    {
        public async Task<int> CreateUserAsync(string userName, string email, string? bio, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Username is required.", nameof(userName));

            var normalizedUserName = userName.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormC);

            if (await dbContext.Users.AnyAsync(u => u.UserName == normalizedUserName, cancellationToken))
                throw new ArgumentException($"Username {normalizedUserName} is already taken.");

            var user = new User
            {
                UserName = normalizedUserName,
                Email = Email.Create(email),
                Bio = bio?.Trim()
            };

            await dbContext.Users.AddAsync(user, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);

            return user.Id;

        }


        public async Task FollowAsync(int followerId, int followeeId, CancellationToken cancellationToken = default)
        {

            if (followerId == followeeId)
                throw new InvalidOperationException("Users cannot follow themselves.");

            var existing = await dbContext.Follows.FindAsync(new { followerId, followeeId }, cancellationToken);

            if (existing is not null)
                return;

            var followerExists = await dbContext.Users.AnyAsync(u => u.Id == followerId, cancellationToken);
            var followeeExists = await dbContext.Users.AnyAsync(u => u.Id == followeeId, cancellationToken);

            if (!followerExists || !followeeExists)
                throw new InvalidOperationException("Both users must exist to create a follow relationship.");

            await dbContext.Follows.AddAsync(new Follow
            {
                FollowerId = followerId,
                FolloweeId = followeeId,
                CreatedAt = DateTime.UtcNow
            },cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);

        }

        public async Task UnFollowAsync(int followerId,int followeeId, CancellationToken cancellationToken=default)
        {
            var existing = await dbContext.Follows.FindAsync(new object[] { followerId, followeeId }, cancellationToken);

            if (existing is null) return;

             dbContext.Follows.Remove(existing);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

}
