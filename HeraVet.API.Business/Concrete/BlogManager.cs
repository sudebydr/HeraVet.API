using AutoMapper;
using HeraVet.API.Business.Abstract;
using HeraVet.API.Core.DTOs.Blog;
using HeraVet.API.Core.Entities;
using HeraVet.API.Core.Interfaces;

namespace HeraVet.API.Business.Concrete;

public class BlogManager : IBlogService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper     _mapper;

    public BlogManager(IUnitOfWork uow, IMapper mapper)
    {
        _uow    = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BlogListDto>> GetAllAsync()
    {
        var blogs = await _uow.Blogs.GetAllWithCategoryAsync();
        return _mapper.Map<IEnumerable<BlogListDto>>(blogs);
    }

    public async Task<BlogListDto?> GetByIdAsync(Guid id)
    {
        var blog = await _uow.Blogs.GetByIdWithCategoryAsync(id);
        return blog is null ? null : _mapper.Map<BlogListDto>(blog);
    }

    public async Task<IEnumerable<BlogListDto>> GetPopularAsync(int count = 5)
    {
        var blogs = await _uow.Blogs.GetPopularWithCategoryAsync(count);
        return _mapper.Map<IEnumerable<BlogListDto>>(blogs);
    }

    public async Task IncrementViewCountAsync(Guid id)
    {
        var blog = await _uow.Blogs.GetByIdAsync(id);
        if (blog is null) return;
        blog.ViewCount++;
        _uow.Blogs.Update(blog);
        await _uow.CompleteAsync();
    }

    public async Task<(bool Success, string Error)> CreateAsync(BlogCreateDto dto)
    {
        var blog = _mapper.Map<Blog>(dto);
        await _uow.Blogs.AddAsync(blog);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> UpdateAsync(BlogUpdateDto dto)
    {
        var blog = await _uow.Blogs.GetByIdAsync(dto.Id);
        if (blog is null) return (false, "Blog yazısı bulunamadı.");

        blog.Title      = dto.Title;
        blog.Content    = dto.Content;
        blog.ImageUrl   = dto.ImageUrl;
        blog.CategoryId = dto.CategoryId;
        blog.UpdatedAt  = DateTime.UtcNow;

        _uow.Blogs.Update(blog);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(Guid id)
    {
        var blog = await _uow.Blogs.GetByIdAsync(id);
        if (blog is null) return (false, "Blog yazısı bulunamadı.");
        _uow.Blogs.Remove(blog);
        await _uow.CompleteAsync();
        return (true, string.Empty);
    }
}
