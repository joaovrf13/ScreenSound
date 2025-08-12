using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ScreenSound.Modelos;


namespace ScreenSound.Banco
{
    public class ScreenSoundContext:DbContext
    {
        public DbSet<Musica> Musicas { get; set; }
        public DbSet<Artista> Artistas { get; set; }
        private string connetionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=\"Screen SoundV0\";Integrated Security=True;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(connetionString).UseLazyLoadingProxies();
        }

      
    }
}
