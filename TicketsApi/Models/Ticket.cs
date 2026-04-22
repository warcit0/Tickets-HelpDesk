namespace TicketsApi.Models;



public class Ticket  // se crea la clase para definir los tickets
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Estado { get; set; } = "Abierto";  // Abierto, EnProgreso, Cerrado
    public string Prioridad { get; set; } = "Media"; // Baja, Media, Alta
    public DateTime FechaCreacion { get; set; }
    public int CategoriaId { get; set; }  // FK
}
