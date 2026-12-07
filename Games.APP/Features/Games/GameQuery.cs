using CORE.Domain;
using CORE.Services;
using Games.APP.Domain;
using Games.APP.Features.Genres;
using Games.APP.Features.Publishers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Games.APP.Features.Games
{
    public class GameQueryRequest : IRequest<IQueryable<GameQueryResponse>>
    {
        public string Title { get; set; }
        public DateTime? ReleaseDateStart { get; set; }
        public DateTime? ReleaseDateEnd { get; set; }
        public double? PriceStart { get; set; }
        public double? PriceEnd { get; set; }
        public bool? IsTopSeller { get; set; }
        public int? PublisherId { get; set; }
        public List<int> GenreIds { get; set; }
    }

    public class GameQueryResponse : Record
    {
        public string Title { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public double Price { get; set; }

        public bool IsTopSeller { get; set; }

        public int? PublisherId { get; set; }

        public List<int> GenreIds { get; set; }

        public string ReleaseDateR { get; set; }

        public string PriceR { get; set; }

        public string IsTopSellerR { get; set; }

        public string PublisherNameR { get; set; }

        public PublisherQueryResponse PublisherR { get; set; }

        public string GenreNamesR { get; set; }

        public List<GenreQueryResponse> GenresR { get; set; }
    }

    public class GameQueryHandler : DbService<Game>, IRequestHandler<GameQueryRequest, IQueryable<GameQueryResponse>>
    {
        public GameQueryHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Game> DbQuery()
        {
            return base.DbQuery().Include(g => g.Publisher)
                .Include(g => g.GameGenres)
                .ThenInclude( gg => gg.Genre)
                .OrderByDescending(g => g.ReleaseDate)
                .ThenBy(g => g.Price)
                .ThenBy(g => g.Title);
        }

        public Task<IQueryable<GameQueryResponse>> Handle(GameQueryRequest request, CancellationToken cancellationToken)
        {
            var entityQuery = DbQuery();
            if (!string.IsNullOrWhiteSpace(request.Title))
                entityQuery = entityQuery.Where(g => g.Title.StartsWith(request.Title.Trim()));
            if (request.ReleaseDateStart.HasValue)
                entityQuery = entityQuery.Where(g => g.ReleaseDate >= request.ReleaseDateStart);
            if (request.ReleaseDateEnd.HasValue)
                entityQuery = entityQuery.Where(g => g.ReleaseDate <= request.ReleaseDateEnd);
            if (request.PriceStart.HasValue)
                entityQuery = entityQuery.Where(g => g.Price >= request.PriceStart);
            if (request.PriceEnd.HasValue)
                entityQuery = entityQuery.Where(g => g.Price <= request.PriceEnd);
            if (request.IsTopSeller.HasValue)
                entityQuery = entityQuery.Where(g => g.IsTopSeller == request.IsTopSeller);
            if (request.PublisherId.HasValue)
                entityQuery = entityQuery.Where(g => g.PublisherId == request.PublisherId);
            if (request.GenreIds is not null && request.GenreIds.Any())
                entityQuery = entityQuery.Where(g => request.GenreIds.All(genreId => g.GameGenres.Select(gg => gg.GenreId).Contains(genreId)));

            var query = entityQuery.Select(g => new GameQueryResponse
            {
                Title = g.Title,
                GenreIds = g.GenreIds,
                Id = g.Id,
                IsTopSeller = g.IsTopSeller,
                Price = g.Price,
                PublisherId = g.PublisherId,
                ReleaseDate = g.ReleaseDate,

                PriceR = g.Price.ToString("C2"),
                IsTopSellerR = g.IsTopSeller ? "Top Seller" : "Non Top Seller",
                ReleaseDateR = g.ReleaseDate.HasValue ? g.ReleaseDate.Value.ToString("MM/dd/yyyy HH:mm:ss") :
                  string.Empty,
                PublisherNameR = g.Publisher.Name,
                PublisherR = new PublisherQueryResponse
                {
                    Id = g.Publisher.Id,
                    Name = g.Publisher.Name
                },
                GenresR = g.GameGenres.Select(gg => new GenreQueryResponse
                {
                    Id = gg.Genre.Id,
                    Name = gg.Genre.Name
                }).ToList(),
                GenreNamesR = string.Join(", ", g.GameGenres.Select(gg => gg.Genre.Name))
            });
            return Task.FromResult(query);
        }
    }
}
