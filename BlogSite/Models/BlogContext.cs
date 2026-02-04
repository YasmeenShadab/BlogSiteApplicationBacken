using Microsoft.EntityFrameworkCore;

namespace BlogSite.Models
{
    public class BlogContext:DbContext
    {
        public BlogContext(DbContextOptions<BlogContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get;set; }
        public DbSet<Blog> Blogs { get;set; }
    }
}
