using System.Net.Http.Json;


public class UserService
{
    private readonly HttpClient _http;

    public UserService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<UserDTO>> GetUsersAsync()
        => await _http.GetFromJsonAsync<List<UserDTO>>("api/users") ?? new List<UserDTO>();

    public async Task<UserDTO?> GetUserAsync(int id)
        => await _http.GetFromJsonAsync<UserDTO>($"api/users/{id}");

    public async Task CreateUserAsync(UserDTO user)
        => await _http.PostAsJsonAsync("api/users", user);

    public async Task UpdateUserAsync(UserDTO user)
        => await _http.PutAsJsonAsync($"api/users/{user.Id}", user);

    public async Task DeleteUserAsync(int id)
        => await _http.DeleteAsync($"api/users/{id}");
}
