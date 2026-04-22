namespace TicketsApi.Models;

public class CategoriaTicket // se crea la clase para definir las categorias de los tickets
{
    public int Id { get; set; }   // id de la categoria
    public string Nombre { get; set; } = "";  // nombre de la categoria, Hardware, Software, Red...
}