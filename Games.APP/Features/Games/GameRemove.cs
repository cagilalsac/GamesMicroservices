using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Games.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Games.APP.Features.Games
{
    public class GameRemoveRequest : Record, IRequest<CommandResponse>
    {
       
    }
    
    public class GameRemoveHandler : DbService<Game>, IRequestHandler<GameRemoveRequest, CommandResponse>
    {
        public GameRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Game> DbQuery()
        {
            return base.DbQuery().Include(g => g.GameGenres);
        }

        public async Task<CommandResponse> Handle(GameRemoveRequest request, CancellationToken cancellationToken)
        {
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Game not found!");
            DbRemove(entity.GameGenres);
            await DbRemoveAsync(entity, cancellationToken);
            return Success(entity.Id, "Game removed successfully.");
        }
    }
}
