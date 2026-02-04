using BlogSite.Controllers;
using BlogSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogSite.Tests.Controllers
{
    public class BlogControllerTests
    {
        private BlogContext _context;
        private BlogController _controller;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BlogContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new BlogContext(options);
            _controller = new BlogController(_context);
        }

        private async Task SeedBlogs()
        {
            var blogs = new List<Blog>
            {
                new Blog { Id = 1, BlogName = "Tech1", Category = "Tech", CreatedAt = DateTime.UtcNow.AddDays(-5) },
                new Blog { Id = 2, BlogName = "Food1", Category = "Food", CreatedAt = DateTime.UtcNow.AddDays(-2) },
                new Blog { Id = 3, BlogName = "Tech2", Category = "Tech", CreatedAt = DateTime.UtcNow }
            };

            _context.Blogs.AddRange(blogs);
            await _context.SaveChangesAsync();
        }

        #region Get All Blogs

        [Test]
        public async Task GetBlogs_ShouldReturnAllBlogs()
        {
            await SeedBlogs();

            var result = await _controller.GetBlogs();

            result.Value.Should().HaveCount(3);
        }

        #endregion

        #region Get Blogs By Category

        [Test]
        public async Task GetBlogs_ByCategory_ShouldReturnBlogs()
        {
            await SeedBlogs();

            var result = await _controller.GetBlogs("Tech");

            result.Result.Should().BeOfType<OkObjectResult>();
        }

        [Test]
        public async Task GetBlogs_ByCategory_ShouldReturnNotFound_WhenNoBlogs()
        {
            await SeedBlogs();

            var result = await _controller.GetBlogs("Sports");

            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region Get Blogs By Date Range

        [Test]
        public async Task GetBlogsByDate_ShouldReturnBadRequest_WhenFromDateGreater()
        {
            var from = DateTime.UtcNow;
            var to = DateTime.UtcNow.AddDays(-1);

            var result = await _controller.GetBlogsByCategoryAndDate(from, to);

            result.Result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Test]
        public async Task GetBlogsByDate_ShouldReturnBlogs_WhenValidRange()
        {
            await SeedBlogs();

            var from = DateTime.UtcNow.AddDays(-10);
            var to = DateTime.UtcNow;

            var result = await _controller.GetBlogsByCategoryAndDate(from, to);

            result.Result.Should().BeOfType<OkObjectResult>();
        }

        [Test]
        public async Task GetBlogsByDate_ShouldReturnNotFound_WhenNoBlogs()
        {
            await SeedBlogs();

            var from = DateTime.UtcNow.AddYears(-5);
            var to = DateTime.UtcNow.AddYears(-4);

            var result = await _controller.GetBlogsByCategoryAndDate(from, to);

            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region Add Blog

        [Test]
        public async Task AddBlog_ShouldCreateBlog_AndReturnOk()
        {
            var blog = new Blog
            {
                BlogName = "NewBlog",
                Category = "Tech",
                CreatedAt = DateTime.UtcNow
            };

            var result = await _controller.AddBlog(blog);

            result.Result.Should().BeOfType<OkObjectResult>();

            _context.Blogs.Count().Should().Be(1);
        }

        #endregion

        #region Update Blog

        [Test]
        public async Task UpdateBlog_ShouldReturnBadRequest_WhenIdMismatch()
        {
            var blog = new Blog { Id = 1, BlogName = "Test" };

            var result = await _controller.UpdateBlog(2, blog);

            result.Should().BeOfType<BadRequestResult>();
        }

        [Test]
        public async Task UpdateBlog_ShouldReturnOk_WhenSuccessful()
        {
            var blog = new Blog
            {
                Id = 1,
                BlogName = "Tech1",
                Category = "Tech",
                CreatedAt = DateTime.UtcNow
            };

            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();

            blog.BlogName = "UpdatedTech1";

            var result = await _controller.UpdateBlog(1, blog);

            result.Should().BeOfType<OkObjectResult>();
        }

        [Test]
        public async Task UpdateBlog_ShouldReturnNotFound_WhenBlogDoesNotExist()
        {
            var blog = new Blog
            {
                Id = 99,
                BlogName = "NonExisting"
            };

            var result = await _controller.UpdateBlog(99, blog);

            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete Blog

        [Test]
        public async Task DeleteBlog_ShouldReturnNotFound_WhenBlogNotExists()
        {
            var result = await _controller.DeleteBlog("UnknownBlog");

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Test]
        public async Task DeleteBlog_ShouldDeleteBlog_AndReturnOk()
        {
            var blog = new Blog
            {
                Id = 1,
                BlogName = "DeleteMe",
                Category = "Tech",
                CreatedAt = DateTime.UtcNow
            };

            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();

            var result = await _controller.DeleteBlog("DeleteMe");

            result.Should().BeOfType<OkObjectResult>();
            _context.Blogs.Count().Should().Be(0);
        }

        #endregion
    }
}
