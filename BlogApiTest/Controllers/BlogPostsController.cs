using BlogApiTest.Application.DTOs.BlogPost;
using BlogApiTest.Application.DTOs.Comment;
using BlogApiTest.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BlogApiTest.Controllers
{
    [ApiController]
    [Route("api/posts")]
    public class BlogPostsController : ControllerBase
    {
        private readonly IBlogPostService _service;
        private readonly IWebHostEnvironment _env;

        public BlogPostsController(IBlogPostService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var posts = await _service.GetAllAsync();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var post = await _service.GetByIdAsync(id);
            return post == null ? NotFound() : Ok(post);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateBlogPostDto dto)
        {
            var imagePath = await UploadImageAsync(dto.Image);
            var id = await _service.CreateAsync(dto, imagePath);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment(Guid id, [FromBody] CreateCommentDto dto)
        {
            await _service.AddCommentAsync(id, dto);
            return NoContent();
        }

        private async Task<string?> UploadImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null) return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/uploads/{fileName}";
        }
    }
}
