using Microsoft.AspNetCore.Mvc;
using BlogSite.Models;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BlogSite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly BlogContext _blogContext;
        public BlogController(BlogContext blogContext)
        {
              _blogContext = blogContext;
        }

        [HttpGet("getAll")]
        public async Task<ActionResult<IEnumerable<Blog>>> GetBlogs()
        {
            if(_blogContext.Blogs == null)
            {
                return NotFound();
            }
            return await _blogContext.Blogs.ToListAsync();
        }

        [HttpGet("{category}")]
        public async Task<ActionResult<IEnumerable<Blog>>> GetBlogs(string category)
        {
            if (_blogContext.Blogs == null)
            {
                return NotFound();
            }

            var blogs = await _blogContext.Blogs
                .Where(b => b.Category == category)
                .ToListAsync();

            if (blogs == null || blogs.Count == 0)
            {
                return NotFound("No blogs found for this category");
            }

            return Ok(blogs);
        }

        [HttpGet("{fromDate}/{toDate}")]
        public async Task<ActionResult<IEnumerable<Blog>>> GetBlogsByCategoryAndDate(DateTime fromDate,DateTime toDate)
        {
            if (_blogContext.Blogs == null)
            {
                return NotFound("Blog table not found");
            }

            if (fromDate > toDate)
            {
                return BadRequest("From date cannot be greater than To date");
            }

            var blogs = await _blogContext.Blogs
                .Where(b => b.CreatedAt >= fromDate
                            && b.CreatedAt <= toDate)
                .ToListAsync();

            if (blogs == null || blogs.Count == 0)
            {
                return NotFound("No blogs found for given category and date range");
            }

            return Ok(blogs);
        }

        [HttpPost("add")]
        public async Task<ActionResult<Blog>> AddBlog(Blog blog)
        {
            blog.CreatedAt= DateTime.Now;
            _blogContext.Blogs.Add(blog);
            await _blogContext.SaveChangesAsync();

            return Ok(new
            {
                message = "Blog created successfully",
                blogId = blog.Id
            });
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateBlog(int id, Blog blog)
        {
            if(id != blog.Id)
            {
                return BadRequest();
            }
            _blogContext.Entry(blog).State= EntityState.Modified;

            try
            {
                blog.CreatedAt = DateTime.Now;
                await _blogContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BlogAvailable(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Ok("Updated Blog Sucessfully");           
        }
        private bool BlogAvailable(int id)
        {
            return (_blogContext.Blogs?.Any(x=> x.Id == id)).GetValueOrDefault();
        }

        [HttpDelete("delete/{blogName}")]
        public async Task<IActionResult> DeleteBlog(string blogName)
        {
            if (_blogContext.Blogs == null)
                return NotFound("Blog table not found");

            var blog = await _blogContext.Blogs
                .FirstOrDefaultAsync(b => b.BlogName == blogName);

            if (blog == null)
                return NotFound("Blog not found");

            _blogContext.Blogs.Remove(blog);
            await _blogContext.SaveChangesAsync();

            return Ok("Blog deleted successfully");
        }
    }
}
