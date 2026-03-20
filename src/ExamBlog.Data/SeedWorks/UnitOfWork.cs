using AutoMapper;
using ExamBlog.Core.Repositories;
using ExamBlog.Core.SeedWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamBlog.Data.SeedWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ExamBlogContext _context;

        public UnitOfWork(ExamBlogContext context, IMapper mapper)
        {
            _context = context;
            Posts = new PostRepository(context, mapper);
        }

        public IPostRepository Posts { get; private set; }

        public IPostRepository Post => throw new NotImplementedException();

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
