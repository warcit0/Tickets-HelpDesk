using Microsoft.AspNetCore.Mvc;
using TicketsApi.Models;
using TicketsApi.Services.Interfaces;

namespace TicketsApi.Controllers;


[ApiController]
[Route("api/[controller]")]

public class CategoriaTicketsController : ControllerBase
{
    private readonly ICategoriaTickets _categoriaTickets;
    public CategoriaTicketsController(ICategoriaTickets categoriaTickets)
    {
        _categoriaTickets = categoriaTickets;
    }

    public class CategoriaTicketDto
    {
        public string Nombre { get; set; }
    }

    [HttpGet]
    public ActionResult<List<CategoriaTicket>> GetCategorias()
    {
        return Ok(_categoriaTickets.ObtenerCategorias());
    }

    [HttpGet("{id}")]
    public ActionResult<CategoriaTicket> GetCategoria(int id)
    {
        var categoria = _categoriaTickets.ObtenerCategoriaId(id);
        if (categoria == null)
        {
            return NotFound();
        }
        return Ok(categoria);
    }


    [HttpPost]
    public ActionResult CreateCategoria(CategoriaTicketDto categoriaDto)
    {
        var categoria = new CategoriaTicket
        {
            Nombre = categoriaDto.Nombre
        };
        _categoriaTickets.CrearCategoria(categoria);
        return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, categoria);
    }

    [HttpPut("{id}")]
    public ActionResult UpdateCategoria(int id, CategoriaTicketDto categoriaDto)
    {
        var existingCategoria = _categoriaTickets.ObtenerCategoriaId(id);
        if (existingCategoria == null)
        {
            return NotFound();
        }
        existingCategoria.Nombre = categoriaDto.Nombre;
        _categoriaTickets.ActualizarCategoria(existingCategoria);
        return Ok(existingCategoria);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteCategoria(int id)
    {
        var existingCategoria = _categoriaTickets.ObtenerCategoriaId(id);
        if (existingCategoria == null)
        {
            return NotFound();
        }
        _categoriaTickets.EliminarCategoria(id);
        return NoContent();
    }
    

}