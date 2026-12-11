using CORE.Domain;
using CORE.Services;
using Games.APP.Domain;
using Games.APP.Features.Games;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Games.APP.Features.Genres
{
    public class GenreQueryRequest : Record, IRequest<IQueryable<GenreQueryResponse>>
    {
    }

    public class GenreQueryResponse : Record
    {
        public string Name { get; set; }

        public int GamesCountR { get; set; }

        public string GameTitlesR { get; set; }

        public List<GameQueryResponse> GamesR { get; set; }
    }

    public class GenreQueryHandler : DbService<Genre>, IRequestHandler<GenreQueryRequest, IQueryable<GenreQueryResponse>>
    {
        
        public GenreQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Genre> DbQuery()
        {
            return base.DbQuery().Include(g => g.GameGenres).ThenInclude(gg => gg.Genre).OrderBy(g => g.Name);
        }

        public Task<IQueryable<GenreQueryResponse>> Handle(GenreQueryRequest request, CancellationToken cancellationToken)
        {
            var query = DbQuery().Select(g => new GenreQueryResponse
            {
                Name = g.Name,
                GamesCountR = g.GameGenres.Count,
                GameTitlesR = string.Join(", ", g.GameGenres.Select(gg => gg.Game.Title)),
                GamesR = g.GameGenres.Select(gg => new GameQueryResponse
                {
                    Id = gg.Game.Id,
                    Title = gg.Game.Title,
                    ReleaseDate = gg.Game.ReleaseDate,
                    Price = gg.Game.Price,
                    IsTopSeller = gg.Game.IsTopSeller,
                    PublisherId = gg.Game.PublisherId,
                    GenreIds = gg.Game.GenreIds
                }).ToList()
            });
            return Task.FromResult(query);
        }
    }
}
