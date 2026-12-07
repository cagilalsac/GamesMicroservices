using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Games.APP.Domain
{
    public class Publisher : Record
    {
        [Required, StringLength(150)]
        public string Name { get; set; }

        public List<Game> Games { get; set; } = new();
     }
}