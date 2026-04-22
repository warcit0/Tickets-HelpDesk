using Microsoft.AspNetCore.Mvc;
using TicketsApi.Models;
using TicketsApi.Services.Interfaces;

namespace TicketsApi.Controllers;


[ApiController]
[Route("api/[controller]")]

public class ComentarioController : ControllerBase
{
    private readonly IComentatorioServices _comentario;
    public ComentarioController(IComentatorioServices comentario)
    {
        _comentario = comentario;
    }

    [HttpGet]
    public ActionResult<List<Comentario>> GetComentarios()
    {
        return Ok(_comentario.ObtenerComentarios());
    }

    [HttpGet("{id}")]

    public ActionResult<Comentario> GetComentario(int id)
    {
        var comentario = _comentario.ObtenerComentarioId(id);
        if (comentario == null)
        {
            return NotFound();
        }
        return Ok(comentario);
    }

    [HttpPost]
    public ActionResult CreateComentario(Comentario comentario)
    {
        _comentario.CrearComentario(comentario);
        return CreatedAtAction(nameof(GetComentario), new { id = comentario.Id }, comentario);
    }

    [HttpPut("{id}")]
    public ActionResult UpdateComentario(int id, Comentario comentario)
    {
        var existingComentario = _comentario.ObtenerComentarioId(id);
        if (existingComentario == null)
        {
            return NotFound();
        }
        comentario.Id = id;
        _comentario.ActualizarComentario(comentario);
        return Ok(comentario);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteComentario(int id)
    {
        var existingComentario = _comentario.ObtenerComentarioId(id);
        if (existingComentario == null)
        {
            return NotFound();
        }
        _comentario.EliminarComentario(id);
        return NoContent();
    }

}