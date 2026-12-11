using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Games.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Games.APP.Features.Publishers
{
    public class PublisherRemoveRequest : Record, IRequest<CommandResponse>
    {
    }

    public class PublisherRemoveHandler : DbService<Publisher>, IRequestHandler<PublisherRemoveRequest, CommandResponse>
    {
        public PublisherRemoveHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Publisher> DbQuery()
        {
            return base.DbQuery().Include(p => p.Games);
        }

        public async Task<CommandResponse> Handle(PublisherRemoveRequest request, CancellationToken cancellationToken)
        {
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Publisher not found!");
            if (entity.Games.Any())
                return Error("Publisher cannot be removed because it has associated games!");
            await DbRemoveAsync(entity, cancellationToken);
            return Success(entity.Id, "Publisher removed successfully.");
        }
    }
}
