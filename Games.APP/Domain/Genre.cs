using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Games.APP.Domain
{
    public class Genre : Record
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        public List<GameGenre> GameGenres { get; set; } = new();
    }
}