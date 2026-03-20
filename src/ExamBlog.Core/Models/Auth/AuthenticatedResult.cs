namespace ExamBlog.Core.Models.Auth
{
    public class AuthenticatedResult
    {
        public string Token { get; set; }
        public required string RefreshToken { get; set; }
    }
}
