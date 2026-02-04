using BlogSite.Controllers;
using BlogSite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

namespace BlogSite.Tests.Controllers
{
    public class UserControllerTests
    {
        private BlogContext _context;
        private UserController _controller;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BlogContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new BlogContext(options);
            _controller = new UserController(_context);
        }

        #region Register Tests

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenFieldsAreMissing()
        {
            var user = new User
            {
                UserName = "",
                Email = "",
                Password = ""
            };

            var result = await _controller.Register(user);

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenEmailIsInvalid()
        {
            var user = new User
            {
                UserName = "Test",
                Email = "invalidemail",
                Password = "Password123"
            };

            var result = await _controller.Register(user);

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenPasswordIsWeak()
        {
            var user = new User
            {
                UserName = "Test",
                Email = "test@gmail.com",
                Password = "pass"
            };

            var result = await _controller.Register(user);

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Test]
        public async Task Register_ShouldReturnBadRequest_WhenUserAlreadyExists()
        {
            var existingUser = new User
            {
                UserName = "Existing",
                Email = "existing@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("Password123"),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(existingUser);
            await _context.SaveChangesAsync();

            var newUser = new User
            {
                UserName = "Test",
                Email = "existing@gmail.com",
                Password = "Password123"
            };

            var result = await _controller.Register(newUser);

            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Test]
        public async Task Register_ShouldReturnOk_WhenUserIsValid()
        {
            var user = new User
            {
                UserName = "Test",
                Email = "test@gmail.com",
                Password = "Password123"
            };

            var result = await _controller.Register(user);

            result.Should().BeOfType<OkObjectResult>();

            var savedUser = _context.Users.FirstOrDefault(u => u.Email == user.Email);
            savedUser.Should().NotBeNull();
            savedUser.Password.Should().NotBe("Password123"); // Should be hashed
        }

        #endregion

        #region Login Tests

        [Test]
        public async Task Login_ShouldReturnUnauthorized_WhenUserDoesNotExist()
        {
            var result = await _controller.Login("nouser@gmail.com", "Password123");

            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Test]
        public async Task Login_ShouldReturnUnauthorized_WhenPasswordIsIncorrect()
        {
            var user = new User
            {
                UserName = "Test",
                Email = "test@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("Password123"),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _controller.Login("test@gmail.com", "WrongPassword");

            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Test]
        public async Task Login_ShouldReturnOk_WithToken_WhenCredentialsAreValid()
        {
            var user = new User
            {
                UserName = "Test",
                Email = "test@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("Password123"),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _controller.Login("test@gmail.com", "Password123");

            result.Should().BeOfType<OkObjectResult>();

            var okResult = result as OkObjectResult;
            okResult.Value.Should().NotBeNull();
        }

        #endregion
    }
}
