
namespace Blog.Application.DTOs
{
    public sealed record CommentDto
    {
        public required string Author {  get; set; }
        public required string Content { get; set; }
        public required DateTime CreatedAt {  get; set; }

    }
}
