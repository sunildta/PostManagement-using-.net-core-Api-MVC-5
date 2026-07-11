using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Application.DTOs.Common;
/// <summary>
/// Every endpoint returns this shape, so the MVC frontend (and Swagger testers) always
/// know what to expect: { success, message, data }.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public static ApiResponse<T> SuccessResponse(T data, string message = "Success")
        => new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> FailureResponse(string message)
        => new() { Success = false, Message = message, Data = default };
   
}