using TicketsApi.Models;


namespace TicketsApi.Services.Interfaces;

public interface ICategoriaTickets // se crea la interfaz para definir los servicios relacionados con las categorias de los tickets, esta interfaz sera implementada por la clase CategoriaTickestsServices
{
    List<CategoriaTicket> ObtenerCategorias();
    CategoriaTicket? ObtenerCategoriaId(int id);
    void CrearCategoria(CategoriaTicket categoria);
    void ActualizarCategoria(CategoriaTicket categoria);
    void EliminarCategoria(int id);
    
}