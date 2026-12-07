using CORE.Domain;

namespace Games.APP.Domain
{
    public class GameGenre : Record
    {
        public int GameId { get; set; }
        public Game Game { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
    }
}