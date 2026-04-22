using System.Net.Http.Json;
using TicketsFrontend.Models;

namespace TicketsFrontend.Services;

public class ComentarioService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "api/comentario";

    public ComentarioService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Comentario>> ObtenerComentarios()
    {
        return await _http.GetFromJsonAsync<List<Comentario>>(BaseUrl) ?? new();
    }

    public async Task<List<Comentario>> ObtenerComentariosPorTicket(int ticketId)
    {
        var todos = await ObtenerComentarios();
        return todos.Where(c => c.TicketId == ticketId).ToList();
    }

    public async Task<Comentario?> CrearComentario(Comentario comentario)
    {
        var response = await _http.PostAsJsonAsync(BaseUrl, comentario);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Comentario>();
    }

    public async Task EliminarComentario(int id)
    {
        var response = await _http.DeleteAsync($"{BaseUrl}/{id}");
        response.EnsureSuccessStatusCode();
    }
}
