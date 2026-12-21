using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class ApiClientService
{
    private static readonly Uri ApiAddress = new("https://localhost:7146/api/");
    private static readonly HttpClient LoginClient = new() { BaseAddress = ApiAddress };
    public static HttpClient AuthenticatedClient { get; } =
        new(new BearerTokenHandler()) { BaseAddress = ApiAddress };
    public static HttpClient Client => AuthenticatedClient;

    public static async Task<bool> LoginAsync(string username, string password)
    {
        SessionManager.Clear();
        using var response = await LoginClient.PostAsJsonAsync("auth/login", new { username, password });
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        var session = await response.Content.ReadFromJsonAsync<LoginResponse>();
        if (session is null || string.IsNullOrWhiteSpace(session.Token) || string.IsNullOrWhiteSpace(session.Role))
        {
            throw new InvalidOperationException("Máy chủ không trả về thông tin phiên hợp lệ.");
        }

        SessionManager.JwtToken = session.Token;
        SessionManager.CurrentUsername = username;
        SessionManager.CurrentRole = session.Role;
        return true;
    }

    public static async Task<bool> ConfirmSuccessAsync(HttpResponseMessage response, string defaultMessage)
    {
        if (response.IsSuccessStatusCode)
        {
            return true;
        }

        var message = response.StatusCode == HttpStatusCode.Forbidden
            ? "Tài khoản hiện tại không có quyền thực hiện thao tác này."
            : defaultMessage;

        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiError>();
            var details = error?.Errors?.Values.SelectMany(errors => errors).ToArray();
            message = details is { Length: > 0 }
                ? string.Join(Environment.NewLine, details)
                : error?.ErrorDetail ?? error?.Message ?? message;
        }

        MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private sealed record LoginResponse(string Token, string Role);
    private sealed record ApiError(string? Message, Dictionary<string, string[]>? Errors, string? ErrorDetail);

    private sealed class BearerTokenHandler() : DelegatingHandler(new HttpClientHandler())
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = SessionManager.JwtToken;
            if (string.IsNullOrEmpty(token))
            {
                throw new HttpRequestException("Vui lòng đăng nhập lại.", null, HttpStatusCode.Unauthorized);
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await base.SendAsync(request, cancellationToken);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                response.Dispose();
                throw new HttpRequestException("Phiên làm việc đã hết hạn. Vui lòng đăng nhập lại.",
                    null, HttpStatusCode.Unauthorized);
            }

            return response;
        }
    }
}
