using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;
using Blazored.LocalStorage;

namespace MyApp.Client.services;

public class AuthHttpMessageHandler : DelegatingHandler
{
    private readonly NavigationManager _navigationManager;
    private readonly ILocalStorageService _localStorage;

    public AuthHttpMessageHandler(NavigationManager navigationManager, ILocalStorageService localStorage)
    {
        _navigationManager = navigationManager;
        _localStorage = localStorage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // 1. Antes de enviar la petición: Intentar poner el token si existe
        var token = await _localStorage.GetItemAsync<string>("authToken");
        if (!string.IsNullOrEmpty(token) && request.Headers.Authorization == null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        // 2. Enviar la petición
        var response = await base.SendAsync(request, cancellationToken);

        // 3. Después de recibir la respuesta: Si es 401, redirigir al login
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _localStorage.RemoveItemAsync("authToken");
            _navigationManager.NavigateTo("/login");
        }

        return response;
    }
}
