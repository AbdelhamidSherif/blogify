using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Blog.Domain.ValueObjects;
using Blog.Infrastructure.Persistence;
using Bogus;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace Blog.Infrastructure.Seed
{
    public static class SeedData
    {
        const int sentenceLimit = 5, wordsLimit = 10;
        public static async Task SeedDb(BlogDbContext context, CancellationToken ct = default)
        {
            var faker = new Faker("en");
            List<User> users = new();

            #region Seed Users
            if (!await context.Users.AnyAsync(ct))
            {

                for (int i = 1; i <= 10; i++)
                {
                    var userName = faker.Internet.UserName().ToLowerInvariant();
                    var email = Email.Create($"{userName}@example.com");

                    users.Add(new User
                    {
                        UserName = userName,
                        Email = email,
                        Bio = faker.Lorem.Sentence(wordsLimit)

                    });
                }
                await context.Users.AddRangeAsync(users, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Seed Posts
            List<Post> posts = new();

            if (!await context.Posts.AnyAsync(ct))
            {
                var random = new Random();

                for (int i = 1; i <= 50; i++)
                {
                    var author = faker.PickRandom(users);
                    posts.Add(new Post
                    {
                        UserId = author.Id,
                        Content = faker.Lorem.Paragraph(random.Next(sentenceLimit))
                    });
                }

                await context.Posts.AddRangeAsync(posts, ct);
                await context.SaveChangesAsync(ct);
            }


            #endregion

            #region Seed Comments
            List<Comment> comments = new();

            if (!await context.Comments.AnyAsync(ct))
            {
                var random = new Random();

                /*foreach (var post in posts)
                {
                    int commentsCount = random.Next(0, 100);
                    for (int i = 1; i <= commentsCount; i++)
                    {
                        var commenter = faker.PickRandom(users);

                        comments.Add(new Comment
                        {
                            UserId = commenter.Id,
                            PostId = post.Id,
                            Content = faker.Lorem.Sentence(random.Next(5, 10))
                        });
                    }
                }*/

                //Another way to seed Randomly
                for (int i = 0; i < 100; i++)
                {
                    var post = faker.PickRandom(posts);
                    var author = faker.PickRandom(users);

                    comments.Add(new Comment
                    {
                        PostId = post.Id,
                        UserId = author.Id,
                        Content = faker.Lorem.Sentence(wordsLimit)
                    });
                }

                await context.Comments.AddRangeAsync(comments, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Seed Reactions

            if (!await context.Reactions.AnyAsync(ct))
            {
                /*List<Reaction> reactions = new();

                var reactionKinds = Enum.GetValues<ReactionKind>();
                var random = new Random();

                foreach (var post in posts)
                {
                    var reactionCounts = random.Next(0, users.Count() + 1);
                    var reactors = faker.PickRandom(users, reactionCounts).ToList();

                    foreach (var reactor in reactors)
                    {
                        var kind = faker.PickRandom(reactionKinds);

                        if (!reactions.Any(r => r.UserId == reactor.Id && r.PostId == post.Id))
                        {
                            reactions.Add(new Reaction
                            {
                                UserId = reactor.Id,
                                PostId = post.Id,
                                CommentId = null,
                                Kind = kind
                            });
                        }
                    }
                }*/


                //Another way to Reactions
                List<Reaction> reactions = new();
                //var reactionKinds = Enum.GetValues<ReactionKind>();
                var reactedUserPosts = new HashSet<(int userId, int postId)>();
                var reactedUserComments = new HashSet<(int, int)>();
                var random = new Random();

                for (int i = 0; i < 1_000; i++)
                {
                    var user = faker.PickRandom(users);
                    var post = faker.PickRandom(posts);
                    var comment = faker.PickRandom(comments);
                    //var kind = faker.PickRandom(reactionKinds);

                    //Another solution instead of get the values of the Enum and filled in list
                    var kind = faker.PickRandom<ReactionKind>();

                    bool reactToPost = random.Next(10) % 2 == 1;

                    if (reactToPost)
                    {
                        if (reactedUserPosts.Add((user.Id, post.Id)))
                        {
                            reactions.Add(new Reaction
                            {
                                UserId = user.Id,
                                PostId = post.Id,
                                Kind = kind
                            });
                        }
                    }
                    else
                    {
                        if (reactedUserComments.Add((user.Id, comment.Id)))
                        {
                            reactions.Add(new Reaction
                            {
                                UserId = user.Id,
                                CommentId = comment.Id,
                                Kind = kind
                            });
                        }
                    }
                }

                await context.Reactions.AddRangeAsync(reactions, ct);
                await context.SaveChangesAsync(ct);
            }
            #endregion

            #region Followings

            const double DENSITY = 0.5;

            var userIds = users.Select(u => u.Id).ToArray();

            var allPairs = (from followerId in userIds
                            from followeeId in userIds
                            where followerId != followeeId
                            select new Follow
                            {
                                FollowerId = followerId,
                                FolloweeId = followeeId,
                            }).ToList();

            var taken = (int)(allPairs.Count*DENSITY);

            var rnd = Random.Shared;
            for (int i  =allPairs.Count-1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);

                var temp = allPairs[i];
                allPairs[i]= allPairs[j];
                allPairs[j] = temp;

                //Tuple swapping (Slower)
                (allPairs[i], allPairs[j]) = (allPairs[j], allPairs[i]);
            }

            var shared = allPairs
                .Take(taken)
                .ToList();

            await context.Follows.AddRangeAsync(shared, ct);
            await context.SaveChangesAsync(ct);

            #endregion
        }
    }
}
