using FluentValidation;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Blog;
using HeraVet.API.Core.DTOs.BlogCategory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
namespace HeraVet.API.Controllers;
 
[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogService                    _blogService;
    private readonly IBlogCategoryService            _categoryService;
    private readonly IValidator<BlogCreateDto>       _createValidator;
    private readonly IValidator<BlogCategoryCreateDto> _categoryValidator;
 
    public BlogController(
        IBlogService                    blogService,
        IBlogCategoryService            categoryService,
        IValidator<BlogCreateDto>       createValidator,
        IValidator<BlogCategoryCreateDto> categoryValidator)
    {
        _blogService       = blogService;
        _categoryService   = categoryService;
        _createValidator   = createValidator;
        _categoryValidator = categoryValidator;
    }
 
    // ── Blog endpoint'leri ─────────────────────────────────────────────────
 
    // GET api/blog  
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
        => Ok(await _blogService.GetAllAsync());
 
    // GET api/blog/{id}
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var blog = await _blogService.GetByIdAsync(id);
        if (blog is null) return NotFound(new { message = "Blog yazisi bulunamadi." });
        return Ok(blog);
    }
 
    // POST api/blog
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] BlogCreateDto dto)
    {
        var validation = await _createValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
        var (success, error) = await _blogService.CreateAsync(dto);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Blog yazisi olusturuldu." });
    }
 
    // PUT api/blog/{id}
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] BlogUpdateDto dto)
    {
        dto.Id = id;
        var (success, error) = await _blogService.UpdateAsync(dto);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Blog yazisi guncellendi." });
    }
 
    // DELETE api/blog/{id}
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _blogService.DeleteAsync(id);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Blog yazisi silindi." });
    }
 
    // GET api/blog/popular?count=5  — herkese açık
    [HttpGet("popular")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPopular([FromQuery] int count = 5)
      => Ok(await _blogService.GetPopularAsync(count));

// POST api/blog/{id}/view  — herkese açık, view counter
    [HttpPost("{id:guid}/view")]
    [AllowAnonymous]
    public async Task<IActionResult> IncrementView(Guid id)
    {
      await _blogService.IncrementViewCountAsync(id);
      return Ok();
    }
    
    
    // ── BlogCategory endpoint'leri ─────────────────────────────────────────
 
    // GET api/blog/categories
    [HttpGet("categories")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCategories()
        => Ok(await _categoryService.GetAllAsync());
 
    // POST api/blog/categories
    [HttpPost("categories")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCategory([FromBody] BlogCategoryCreateDto dto)
    {
        var validation = await _categoryValidator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });
 
        var (success, error) = await _categoryService.CreateAsync(dto);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Kategori olusturuldu." });
    }
 
    // PUT api/blog/categories/{id}
    [HttpPut("categories/{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] BlogCategoryUpdateDto dto)
    {
        dto.Id = id;
        var (success, error) = await _categoryService.UpdateAsync(dto);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Kategori guncellendi." });
    }
 
    // DELETE api/blog/categories/{id}
    [HttpDelete("categories/{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        var (success, error) = await _categoryService.DeleteAsync(id);
        if (!success) return BadRequest(new { message = error });
 
        return Ok(new { message = "Kategori pasife alindi." });
    }
}
 
