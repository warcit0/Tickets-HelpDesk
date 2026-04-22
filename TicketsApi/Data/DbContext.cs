using Microsoft.EntityFrameworkCore;
using TicketsApi.Models;

namespace TicketsApi.Data;


public class TicketsDbContext : DbContext
{
    public TicketsDbContext(DbContextOptions<TicketsDbContext> options) : base(options)
    {
    }

    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<CategoriaTicket> Categorias { get; set; }
    public DbSet<Comentario> Comentarios { get; set; }
}