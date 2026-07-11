using PostManagement.Application.DTOs.Posts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Application.Interfaces.Services;

//Post services interface 
public interface IPostService
{
    Task<IEnumerable<PostDto>> GetAllPostsAsync();
    Task<PostDto> GetPostByIdAsync(int id);
    Task<PostDto> CreatePostAsync(CreatePostDto dto, int authorId);
    Task<PostDto> UpdatePostAsync(int id, UpdatePostDto dto, int currentUserId, string currentUserRole);
    Task DeletePostAsync(int id, int currentUserId, string currentUserRole);
}
