using TicketsApi.Models;


namespace TicketsApi.Services.Interfaces;


public interface ITicketServices  // se crea la interfaz para definir los servicios relacionados con los tickets, esta interfaz sera implementada por la clase TicketServices
{
    List<Ticket> ObtenerTickets();  
    Ticket? ObtenerTicketId(int id);
    void CrearTicket(Ticket ticket);
    void ActualizarTicket(Ticket ticket);
    void EliminarTicket(int id);
    

}