using Microsoft.EntityFrameworkCore;

namespace Games.APP.Domain
{
    public class GamesDb : DbContext
    {
        public DbSet<Game> Games { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<GameGenre> GameGenres { get; set; }

        public GamesDb(DbContextOptions options) : base(options)
        {
        }
    }
}
