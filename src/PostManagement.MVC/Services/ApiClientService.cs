using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PostManagement.MVC.Models;

namespace PostManagement.MVC.Services
{
    public class ApiClientService
    {
        private readonly string _baseUrl;

        public ApiClientService()
        {
            _baseUrl = (ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "https://localhost:7000/").TrimEnd('/') + "/";
        }

        public Task<ApiClientResult<AuthResult>> RegisterAsync(RegisterViewModel model)
        {
            return SendAsync<AuthResult>(HttpMethod.Post, "api/auth/register", model, false);
        }

        public Task<ApiClientResult<AuthResult>> LoginAsync(LoginViewModel model)
        {
            return SendAsync<AuthResult>(HttpMethod.Post, "api/auth/login", model, false);
        }

        public Task<ApiClientResult<object>> LogoutAsync(string refreshToken)
        {
            return SendAsync<object>(HttpMethod.Post, "api/auth/logout", new { refreshToken = refreshToken }, true);
        }

        public Task<ApiClientResult<PostViewModel[]>> GetPostsAsync()
        {
            return SendAsync<PostViewModel[]>(HttpMethod.Get, "api/posts", null, true);
        }

        public Task<ApiClientResult<PostViewModel>> GetPostAsync(int id)
        {
            return SendAsync<PostViewModel>(HttpMethod.Get, "api/posts/" + id, null, true);
        }

        public Task<ApiClientResult<PostViewModel>> CreatePostAsync(PostFormViewModel model)
        {
            return SendAsync<PostViewModel>(HttpMethod.Post, "api/posts", new { title = model.Title, content = model.Content }, true);
        }

        public Task<ApiClientResult<PostViewModel>> UpdatePostAsync(PostFormViewModel model)
        {
            return SendAsync<PostViewModel>(HttpMethod.Put, "api/posts/" + model.Id, new { title = model.Title, content = model.Content }, true);
        }

        public Task<ApiClientResult<object>> DeletePostAsync(int id)
        {
            return SendAsync<object>(HttpMethod.Delete, "api/posts/" + id, null, true);
        }

        private async Task<ApiClientResult<T>> SendAsync<T>(HttpMethod method, string relativeUrl, object body, bool requiresAuth)
        {
            if (requiresAuth && !await EnsureAccessTokenAsync())
                return ApiClientResult<T>.Fail("Your session has expired. Please log in again.");

            var response = await SendRawAsync(method, relativeUrl, body, requiresAuth);

            if (response.StatusCode == HttpStatusCode.Unauthorized && requiresAuth && await RefreshTokenAsync())
                response = await SendRawAsync(method, relativeUrl, body, true);

            return await ReadResultAsync<T>(response);
        }

        private async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string relativeUrl, object body, bool includeToken)
        {
            var handler = new HttpClientHandler();
            if (handler.SupportsAutomaticDecompression)
                handler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            using (var client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri(_baseUrl);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (includeToken && SessionTokenStore.Current != null)
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionTokenStore.Current.AccessToken);

                using (var request = new HttpRequestMessage(method, relativeUrl))
                {
                    if (body != null)
                    {
                        var json = JsonConvert.SerializeObject(body);
                        request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    }

                    return await client.SendAsync(request);
                }
            }
        }

        private async Task<ApiClientResult<T>> ReadResultAsync<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
                return response.IsSuccessStatusCode
                    ? ApiClientResult<T>.Ok(default(T), "Success")
                    : ApiClientResult<T>.Fail(response.ReasonPhrase);

            try
            {
                var apiResponse = JsonConvert.DeserializeObject<ApiResponse<T>>(content);
                if (apiResponse != null)
                {
                    if (response.IsSuccessStatusCode && apiResponse.Success)
                        return ApiClientResult<T>.Ok(apiResponse.Data, apiResponse.Message);

                    return ApiClientResult<T>.Fail(apiResponse.Message);
                }
            }
            catch (JsonException)
            {
            }

            return ApiClientResult<T>.Fail(response.IsSuccessStatusCode ? "Unexpected API response." : content);
        }

        private async Task<bool> EnsureAccessTokenAsync()
        {
            var session = SessionTokenStore.Current;
            if (session == null || session.IsExpired)
                return false;

            if (session.AccessTokenExpiresAt > DateTime.UtcNow.AddMinutes(1))
                return true;

            return await RefreshTokenAsync();
        }

        private async Task<bool> RefreshTokenAsync()
        {
            var session = SessionTokenStore.Current;
            if (session == null || session.IsExpired)
                return false;

            var result = await SendAsync<AuthResult>(HttpMethod.Post, "api/auth/refresh-token", new { refreshToken = session.RefreshToken }, false);
            if (!result.Success || result.Data == null)
            {
                SessionTokenStore.Clear();
                return false;
            }

            SessionTokenStore.Save(result.Data);
            return true;
        }
    }
}
