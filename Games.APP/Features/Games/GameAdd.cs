using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Games.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Games.APP.Features.Games
{
    public class GameAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(250)]
        public string Title { get; set; }

        public DateTime? ReleaseDate { get; set; }
        public double Price { get; set; }
        public bool IsTopSeller { get; set; }
        public int? PublisherId { get; set; }
        public List<int> GenreIds { get; set; }
    }

    public class GameAddHandler : DbService<Game>, IRequestHandler<GameAddRequest, CommandResponse>
    {
        public GameAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(GameAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(g => g.Title == request.Title.Trim(), cancellationToken))
                return Error("Game with the same title already exists!");
            var entity = new Game
            {
                Title = request.Title.Trim(),
                ReleaseDate = request.ReleaseDate,
                Price = request.Price,
                IsTopSeller = request.IsTopSeller,
                PublisherId = request.PublisherId,
                GenreIds = request.GenreIds
            };
            await DbAddAsync(entity, cancellationToken);
            return Success(entity.Id, "Game added successfully.");
        }
    }
}
