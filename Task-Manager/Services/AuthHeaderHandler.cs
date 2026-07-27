using System.Net;
using System.Net.Http.Headers;
namespace Task_Manager.Services;

public class AuthHeaderHandler : DelegatingHandler
{
    private readonly ITokenService _tokenService;
    private readonly INavigationService _navigationService;

    public AuthHeaderHandler(
        ITokenService tokenService,
        INavigationService navigationService)
    {
        _tokenService = tokenService;
        _navigationService = navigationService;
    }
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await _tokenService.GetAsync();

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _navigationService.LogoutAsync();
        }

        return response;
    }
}