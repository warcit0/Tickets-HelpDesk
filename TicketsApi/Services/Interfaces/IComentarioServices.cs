using TicketsApi.Models;


namespace TicketsApi.Services.Interfaces;

public interface IComentatorioServices
{
    List<Comentario> ObtenerComentarios();
    Comentario? ObtenerComentarioId(int id);
    void CrearComentario(Comentario comentario);
    void ActualizarComentario(Comentario comentario);
    void EliminarComentario(int id);
    
}

