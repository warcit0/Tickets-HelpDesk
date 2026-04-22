using Microsoft.AspNetCore.Mvc;
using TicketsApi.Models;
using TicketsApi.Services.Interfaces;

namespace TicketsApi.Controllers;

[ApiController]

[Route("api/[controller]")]

public class TicketController : ControllerBase  
{
    private readonly ITicketServices _ticketServices;

    public TicketController(ITicketServices ticketServices)  // se inyecta la interfaz ITicketServices en el constructor del controlador para poder utilizar los servicios relacionados con los tickets
    {
        _ticketServices = ticketServices;
    }

    [HttpGet]
    public ActionResult<List<Ticket>> GetTickets()  
    {
        return Ok(_ticketServices.ObtenerTickets());
    }

    [HttpGet("{id}")]
    public ActionResult<Ticket> GetTicket(int id)
    {
        var ticket = _ticketServices.ObtenerTicketId(id);
        if (ticket == null)
        {
            return NotFound();
        }
        return Ok(ticket);
    }

    [HttpPost]

    public ActionResult CreateTicket(Ticket ticket)
    {
        _ticketServices.CrearTicket(ticket);
        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id}")]
    public ActionResult UpdateTicket(int id, Ticket ticket)
    {
        var existingTicket = _ticketServices.ObtenerTicketId(id);
        if (existingTicket == null)
        {
            return NotFound();
        }
        ticket.Id = id;
        _ticketServices.ActualizarTicket(ticket);
        return Ok(ticket);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteTicket(int id)
    {
        var existingTicket = _ticketServices.ObtenerTicketId(id);
        if (existingTicket == null)
        {
            return NotFound();
        }
        _ticketServices.EliminarTicket(id);
        return NoContent();
    }



}

