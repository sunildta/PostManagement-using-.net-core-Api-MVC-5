using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PostManagement.Application.DTOs.Common;
using PostManagement.Application.DTOs.Posts;
using PostManagement.Application.Interfaces.Services;
using PostManagement.Domain.Entities;
using System.Security.Claims;

namespace PostManagement.Api.Controllers;


[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;
    private readonly IValidator<CreatePostDto> _createValidator;
    private readonly IValidator<UpdatePostDto> _updateValidator;

    public PostsController(
        IPostService postService,
        IValidator<CreatePostDto> createValidator,
        IValidator<UpdatePostDto> updateValidator)
    {
        _postService = postService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>Protected: only logged-in users can browse posts.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<PostDto>>>> GetAll()
    {
        var posts = await _postService.GetAllPostsAsync();
        return Ok(ApiResponse<IEnumerable<PostDto>>.SuccessResponse(posts));
    }

    /// <summary>Protected: only logged-in users can view a single post.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<PostDto>>> GetById(int id)
    {
        var post = await _postService.GetPostByIdAsync(id);
        return Ok(ApiResponse<PostDto>.SuccessResponse(post));
    }

    /// <summary>Protected: requires a valid access token. The post's author is the logged-in user.</summary>
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<PostDto>>> Create([FromBody] CreatePostDto request)
    {
        var validationResult = await _createValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(ApiResponse<object>.FailureResponse(
                string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))));

        var created = await _postService.CreatePostAsync(request, GetCurrentUserId());

        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<PostDto>.SuccessResponse(created, "Post created successfully."));
    }

    /// <summary>Protected: only the post's author or an Admin may update it.</summary>
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<PostDto>>> Update(int id, [FromBody] UpdatePostDto request)
    {
        var validationResult = await _updateValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(ApiResponse<object>.FailureResponse(
                string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))));

        var updated = await _postService.UpdatePostAsync(id, request, GetCurrentUserId(), GetCurrentUserRole());
        return Ok(ApiResponse<PostDto>.SuccessResponse(updated, "Post updated successfully."));
    }

    /// <summary>Protected: only the post's author or an Admin may delete it.</summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _postService.DeletePostAsync(id, GetCurrentUserId(), GetCurrentUserRole());
        return Ok(ApiResponse<object>.SuccessResponse(new { }, "Post deleted successfully."));
    }

    private int GetCurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string GetCurrentUserRole() =>
        User.FindFirstValue(ClaimTypes.Role) ?? "User";
}
