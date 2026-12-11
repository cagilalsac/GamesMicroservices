using CORE.Domain;
using CORE.Services;
using Games.APP.Domain;
using Games.APP.Features.Games;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Games.APP.Features.Publishers
{
    public class PublisherQueryRequest : Record, IRequest<IQueryable<PublisherQueryResponse>>
    {
    }

    public class PublisherQueryResponse : Record
    {
        public string Name { get; set; }

        public int GamesCountR { get; set; }

        public string GameTitlesR { get; set; }

        public List<GameQueryResponse> GamesR { get; set; }
    }

    public class PublisherQueryHandler : DbService<Publisher>, IRequestHandler<PublisherQueryRequest, IQueryable<PublisherQueryResponse>>
    {
        public PublisherQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Publisher> DbQuery()
        {
            return base.DbQuery().Include(p => p.Games).OrderBy(p => p.Name);
        }

        public Task<IQueryable<PublisherQueryResponse>> Handle(PublisherQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(p => new PublisherQueryResponse
            {
                Name = p.Name,
                GamesCountR = p.Games.Count,
                GameTitlesR = string.Join(", ", p.Games.Select(g => g.Title)),
                GamesR = p.Games.Select(g => new GameQueryResponse
                {
                    Id = g.Id,
                    Title = g.Title,
                    ReleaseDate = g.ReleaseDate,
                    Price = g.Price,
                    IsTopSeller = g.IsTopSeller,
                    PublisherId = g.PublisherId,
                    GenreIds = g.GenreIds
                }).ToList()
            });
            return Task.FromResult(query);
        }
    }
}
