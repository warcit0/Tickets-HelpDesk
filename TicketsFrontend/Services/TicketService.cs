using System.Net.Http.Json;
using TicketsFrontend.Models;

namespace TicketsFrontend.Services;

public class TicketService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "api/ticket";

    public TicketService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Ticket>> ObtenerTickets()
    {
        return await _http.GetFromJsonAsync<List<Ticket>>(BaseUrl) ?? new();
    }

    public async Task<Ticket?> ObtenerTicketPorId(int id)
    {
        return await _http.GetFromJsonAsync<Ticket>($"{BaseUrl}/{id}");
    }

    public async Task<Ticket?> CrearTicket(Ticket ticket)
    {
        var response = await _http.PostAsJsonAsync(BaseUrl, ticket);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Ticket>();
    }

    public async Task ActualizarTicket(int id, Ticket ticket)
    {
        var response = await _http.PutAsJsonAsync($"{BaseUrl}/{id}", ticket);
        response.EnsureSuccessStatusCode();
    }

    public async Task EliminarTicket(int id)
    {
        var response = await _http.DeleteAsync($"{BaseUrl}/{id}");
        response.EnsureSuccessStatusCode();
    }
}
