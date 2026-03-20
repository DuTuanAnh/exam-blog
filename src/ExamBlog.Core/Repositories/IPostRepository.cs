using ExamBlog.Core.Domain.Content;
using ExamBlog.Core.Models;
using ExamBlog.Core.Models.Content;
using ExamBlog.Core.SeedWorks;

namespace ExamBlog.Core.Repositories
{
    public interface IPostRepository : IRepository<Post,Guid>
    {
        Task<List<Post>> GetPopularPostsAsync(int count);

        Task<PagedResult<PostInListDto>>GetPostsPagingAsync(string? keyword, Guid? categoryId, int pageIndex = 1, int pageSize = 10);
    }
}
