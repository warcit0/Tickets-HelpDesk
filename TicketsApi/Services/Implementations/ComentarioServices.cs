using TicketsApi.Data;
using TicketsApi.Models;
using TicketsApi.Services.Interfaces;


namespace TicketsApi.Services.Implementations;

public class ComentarioServices : IComentatorioServices
{
    private readonly TicketsDbContext _context;

    public ComentarioServices(TicketsDbContext context)
    {
        _context = context;
    }

    public List<Comentario> ObtenerComentarios()
    {
        return _context.Comentarios.ToList();
    }

    public Comentario? ObtenerComentarioId(int id)
    {
        return _context.Comentarios.FirstOrDefault(c => c.Id == id);
    }

    public void CrearComentario(Comentario comentario)
    {
        _context.Comentarios.Add(comentario);
        _context.SaveChanges();
    }

    public void ActualizarComentario(Comentario comentario)
    {
        var ComentarioExistente = _context.Comentarios.FirstOrDefault(c => c.Id == comentario.Id);
        if (ComentarioExistente != null)
        {
            ComentarioExistente.Texto = comentario.Texto;
            ComentarioExistente.TicketId = comentario.TicketId;
            _context.SaveChanges();
        }
    }

    public void EliminarComentario(int id)
    {
        var ComentarioExistente = _context.Comentarios.FirstOrDefault(c => c.Id == id);
        if (ComentarioExistente != null)
        {
            _context.Comentarios.Remove(ComentarioExistente);
            _context.SaveChanges();
        }
    }


}