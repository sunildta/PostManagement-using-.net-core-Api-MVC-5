using PostManagement.Application.Common.Exceptions;
using PostManagement.Application.DTOs.Posts;
using PostManagement.Application.Interfaces.Repositories;
using PostManagement.Application.Interfaces.Services;
using PostManagement.Domain.Entities;

namespace PostManagement.Application.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepository;
    public PostService(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }
    public async Task<IEnumerable<PostDto>> GetAllPostsAsync()
    {
        var posts = await _postRepository.GetAllAsync();
        return posts.Select(MapToDto);
    }
    public async Task<PostDto> GetPostByIdAsync(int id)
    {
        var post = await _postRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Post with id {id} was not found.");

        return MapToDto(post);
    }
    public async Task<PostDto> CreatePostAsync(CreatePostDto dto, int authorId)
    {
        var post = new Post
        {
            Title = dto.Title,
            Content = dto.Content,
            AuthorId = authorId,
            CreatedAt = DateTime.UtcNow
        };

        post.Id = await _postRepository.CreateAsync(post);

        //refetch so response include joined AutherUsername
        var created = await _postRepository.GetByIdAsync(post.Id)
            ?? throw new NotFoundException("Post was created but could not be retrieved.");
        return MapToDto(created);
    }
    public async Task<PostDto> UpdatePostAsync(int id, UpdatePostDto dto, int currentUserId, string currentUserRole)
    {
        var post = await _postRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Post with id {id} was not found.");

        EnsureOwnerOrAdmin(post, currentUserId, currentUserRole);

        post.Title = dto.Title;
        post.Content = dto.Content;
        post.UpdatedAt = DateTime.UtcNow;

        await _postRepository.UpdateAsync(post);

        return MapToDto(post);
    }

    public async Task DeletePostAsync(int id, int currentUserId, string currentUserRole)
    {
        var post = await _postRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Post with id {id} was not found.");

        EnsureOwnerOrAdmin(post, currentUserId, currentUserRole);

        await _postRepository.DeleteAsync(id);
    }

    /// <summary>Only the post's author or an Admin may update/delete it.</summary>
    private static void EnsureOwnerOrAdmin(Post post, int currentUserId, string currentUserRole)
    {
        var isOwner = post.AuthorId == currentUserId;
        var isAdmin = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase);

        if (!isOwner && !isAdmin)
            throw new ForbiddenException("You are not allowed to modify a post that does not belong to you.");
    }

    private static PostDto MapToDto(Post post) => new()
    {
        Id = post.Id,
        Title = post.Title,
        Content = post.Content,
        AuthorId = post.AuthorId,
        AuthorUsername = post.AuthorUsername ?? string.Empty,
        CreatedAt = post.CreatedAt,
        UpdatedAt = post.UpdatedAt
    };
}
