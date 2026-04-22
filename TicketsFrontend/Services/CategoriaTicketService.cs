using System.Net.Http.Json;
using TicketsFrontend.Models;

namespace TicketsFrontend.Services;

public class CategoriaTicketService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "api/categoriatickets";

    public CategoriaTicketService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<CategoriaTicket>> ObtenerCategorias()
    {
        return await _http.GetFromJsonAsync<List<CategoriaTicket>>(BaseUrl) ?? new();
    }

    public async Task<CategoriaTicket?> ObtenerCategoriaPorId(int id)
    {
        return await _http.GetFromJsonAsync<CategoriaTicket>($"{BaseUrl}/{id}");
    }

    public async Task<CategoriaTicket?> CrearCategoria(CategoriaTicketDto dto)
    {
        var response = await _http.PostAsJsonAsync(BaseUrl, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoriaTicket>();
    }

    public async Task ActualizarCategoria(int id, CategoriaTicketDto dto)
    {
        var response = await _http.PutAsJsonAsync($"{BaseUrl}/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task EliminarCategoria(int id)
    {
        var response = await _http.DeleteAsync($"{BaseUrl}/{id}");
        response.EnsureSuccessStatusCode();
    }
}
