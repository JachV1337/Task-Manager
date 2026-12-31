using System.Net;
using System.Net.Http.Headers;
using Task_Manager.Infrastructure.Services;

namespace Task_Manager.Services;

public class AuthHeaderHandler : DelegatingHandler
{
    private readonly ITokenService _tokenService;
    private readonly INavigationService _navigationService;
    private readonly AuthApiService _authApiService;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public AuthHeaderHandler(
        ITokenService tokenService,
        INavigationService navigationService,
        AuthApiService authApiService)
    {
        _tokenService = tokenService;
        _navigationService = navigationService;
        _authApiService = authApiService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var tokenUsed = await _tokenService.GetAsync();
        SetBearerToken(request, tokenUsed);

        var response = await base.SendAsync(request, cancellationToken);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
        {
            return response;
        }

        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            var currentToken = await _tokenService.GetAsync();
            var accessToken = currentToken != tokenUsed
                ? currentToken
                : await RefreshTokensAsync();

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                await _navigationService.LogoutAsync();
                return response;
            }

            response.Dispose();
            using var retryRequest = await CloneRequestAsync(request, cancellationToken);
            SetBearerToken(retryRequest, accessToken);
            response = await base.SendAsync(retryRequest, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await _navigationService.LogoutAsync();
            }

            return response;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private async Task<string?> RefreshTokensAsync()
    {
        var refreshToken = await _tokenService.GetRefreshTokenAsync();
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return null;
        }

        var tokens = await _authApiService.Refresh(refreshToken);
        if (tokens == null)
        {
            return null;
        }

        await _tokenService.SaveAsync(tokens.AccessToken, tokens.RefreshToken);
        return tokens.AccessToken;
    }

    private static void SetBearerToken(HttpRequestMessage request, string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static async Task<HttpRequestMessage> CloneRequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version,
            VersionPolicy = request.VersionPolicy
        };

        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        if (request.Content != null)
        {
            var content = new ByteArrayContent(
                await request.Content.ReadAsByteArrayAsync(cancellationToken));
            foreach (var header in request.Content.Headers)
            {
                content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            clone.Content = content;
        }

        return clone;
    }
}
