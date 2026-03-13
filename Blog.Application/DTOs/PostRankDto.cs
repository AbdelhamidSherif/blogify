

namespace Blog.Application.DTOs
{
    public sealed record PostRankDto
    {
        public required int PostId { get; init; }
        public required string Snippet { get; init; }
        public required double Score { get; init; }
    }
}
