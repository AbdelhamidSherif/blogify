using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Configurations
{
    public class ReactionConfiguration : IEntityTypeConfiguration<Reaction>
    {
        public void Configure(EntityTypeBuilder<Reaction> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Kind)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasIndex(r => new { r.PostId, r.UserId, r.Kind }).IsUnique();

            builder.HasIndex(r => new { r.CommentId, r.UserId, r.Kind }).IsUnique();


            builder.HasOne(r => r.Post)
                    .WithMany(p => p.Reactions)
                    .HasForeignKey(r => r.PostId);

            builder.HasOne(r => r.Comment)
                .WithMany(p => p.Reactions)
                .HasForeignKey(r => r.CommentId);

            builder.HasOne(r => r.User)
                .WithMany(u => u.Reactions)
                .HasForeignKey(r => r.UserId);

        }
    }
}
