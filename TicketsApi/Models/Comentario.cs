namespace TicketsApi.Models;

public class Comentario // se crea la clase para definir los comentarios de los tickets
{
    public int Id { get; set; }
    public int TicketId { get; set; }  // FK
    public string Texto { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Autor { get; set; } = "";
}