using TicketsApi.Data;
using TicketsApi.Models;
using TicketsApi.Services.Interfaces;


namespace TicketsApi.Services.Implementations;


public class TicketServices : ITicketServices  // creamos la clase para implementar los diferentes servicios relacionados con los tickets
{
    private readonly TicketsDbContext _context;   // inyectamos el contexto de la clase a la db

    public TicketServices(TicketsDbContext context)  // se crea el constructor para inicializar el contexto
    {
        _context = context;
    }

    public List<Ticket> ObtenerTickets()  // se crea el metodo para obtener toda la lista de tickets, por eso se una List<Ticket>
    {
        return _context.Tickets.ToList();
    }

    public Ticket? ObtenerTicketId(int id)  // se crea el metodo para obtener un ticket especifico por su id y se retorna un Ticket, el ? indica que puede retornar null si no se encuentra el ticket
    {
        return _context.Tickets.FirstOrDefault(t => t.Id == id);
    }

    public void CrearTicket(Ticket ticket)  // se crea el metodo para crear un nuevo ticket, se recibe un objeto de tipo Ticket y no retorna nada (void)
    {
        _context.Tickets.Add(ticket);
        _context.SaveChanges();
    }

    public void ActualizarTicket(Ticket ticket)  // se crea el metodo para actualizar un ticket existente, se recibe un objeto de tipo Ticket con los datos actualizados y no retorna nada (void)
    {
        var TicketExistente = _context.Tickets.FirstOrDefault(t => t.Id == ticket.Id);
        if (TicketExistente != null)
        {
            TicketExistente.Titulo = ticket.Titulo;
            TicketExistente.Descripcion = ticket.Descripcion;
            TicketExistente.Estado = ticket.Estado;
            TicketExistente.Prioridad = ticket.Prioridad;
            TicketExistente.CategoriaId = ticket.CategoriaId;
            _context.SaveChanges();
        }
    }


    public void EliminarTicket(int id)  //se crea el metodo para eliminar el ticket por su id, se recibe el id del ticket a eliminar y no retorna nada (void)
    {
        var TicketExistente = _context.Tickets.FirstOrDefault(t => t.Id == id); 
        if (TicketExistente != null) // si el ticket existe, se elimina de la base de datos y se guardan los cambios, si no existe no se hace nada
        {
            _context.Tickets.Remove(TicketExistente);
            _context.SaveChanges();
        }
    }


}