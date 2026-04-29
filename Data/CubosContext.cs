using ApiExamenCubos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiExamenCubos.Data
{
    public class CubosContext : DbContext
    {
        public CubosContext( DbContextOptions<CubosContext> options ) : base(options)
        {
        }
        public DbSet<Cubo> Cubo { get; set; }
        public DbSet<UsuarioCubo> UsuarioCubo { get; set; }
        public DbSet<CompraCubos> CompraCubos { get; set; }
    }
}
