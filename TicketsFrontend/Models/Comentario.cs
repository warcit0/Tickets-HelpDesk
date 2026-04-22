namespace TicketsFrontend.Models;

public class Comentario
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string Texto { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Autor { get; set; } = "";
}
