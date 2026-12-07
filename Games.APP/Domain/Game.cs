using CORE.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Games.APP.Domain
{
    public class Game : Record
    {
        [Required, StringLength(250)]
        public string Title  { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public double Price { get; set; }

        public bool IsTopSeller { get; set; }

        public int? PublisherId { get; set; }

        public Publisher Publisher { get; set; }

        public List<GameGenre> GameGenres { get; set; } = new();

        [NotMapped]
        public List<int> GenreIds 
        {
            get => GameGenres.Select(gg => gg.GenreId).ToList(); 
            set => GameGenres = value.Select(genreId => new GameGenre
            {
                GenreId = genreId
            }).ToList(); 
        }
    }
}
