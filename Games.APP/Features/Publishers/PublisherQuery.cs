using CORE.Domain;
using Games.APP.Features.Games;

namespace Games.APP.Features.Publishers
{
    public class PublisherQueryResponse : Record
    {
        public string Name { get; set; }

        public int GamesCountR { get; set; }

        public List<GameQueryResponse> GamesR { get; set; }
    }
}
