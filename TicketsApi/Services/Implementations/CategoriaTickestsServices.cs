using TicketsApi.Data;
using TicketsApi.Models;
using TicketsApi.Services.Interfaces;

namespace TicketsApi.Services.Implementations;

public class CategoriaTickests : ICategoriaTickets
{
    private readonly TicketsDbContext _context;

    public CategoriaTickests(TicketsDbContext context)
    {
        _context = context;
    }

    public List<CategoriaTicket> ObtenerCategorias()
    {
        return _context.Categorias.ToList();
    }

    public CategoriaTicket? ObtenerCategoriaId(int id)
    {
        return _context.Categorias.FirstOrDefault(c => c.Id == id);
    }

    public void CrearCategoria(CategoriaTicket categoria)
    {
        _context.Categorias.Add(categoria);
        _context.SaveChanges();
    }

    public void ActualizarCategoria(CategoriaTicket categoria)
    {
        var CategoriaExistente = _context.Categorias.FirstOrDefault(c => c.Id == categoria.Id);
        if (CategoriaExistente != null)
        {
            CategoriaExistente.Nombre = categoria.Nombre;
            _context.SaveChanges();
        }
    }

    public void EliminarCategoria(int id)
    {
        var CategoriaExistente = _context.Categorias.FirstOrDefault(c => c.Id == id);
        if (CategoriaExistente != null)
        {
            _context.Categorias.Remove(CategoriaExistente);
            _context.SaveChanges();
        }
    }
}