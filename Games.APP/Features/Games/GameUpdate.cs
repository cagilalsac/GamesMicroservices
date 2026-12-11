using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Games.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Games.APP.Features.Games
{
    public class GameUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(250)]
        public string Title { get; set; }

        public DateTime? ReleaseDate { get; set; }
        public double Price { get; set; }
        public bool IsTopSeller { get; set; }
        public int? PublisherId { get; set; }
        public List<int> GenreIds { get; set; }
    }

    public class GameUpdateHandler : DbService<Game>, IRequestHandler<GameUpdateRequest, CommandResponse>
    {
        public GameUpdateHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Game> DbQuery()
        {
            return base.DbQuery().Include(g => g.GameGenres);
        }

        public async Task<CommandResponse> Handle(GameUpdateRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(g => g.Id != request.Id && g.Title == request.Title.Trim(), cancellationToken))
                return Error("Game with the same title already exists!");
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Game not found!");
            DbRemove(entity.GameGenres);
            entity.Title = request.Title.Trim();
            entity.ReleaseDate = request.ReleaseDate;
            entity.Price = request.Price;
            entity.IsTopSeller = request.IsTopSeller;
            entity.PublisherId = request.PublisherId;
            entity.GenreIds = request.GenreIds;
            await DbUpdateAsync(entity, cancellationToken);
            return Success(entity.Id, "Game updateed successfully.");
        }
    }
}
