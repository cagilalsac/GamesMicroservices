using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Games.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Games.APP.Features.Publishers
{
    public class PublisherUpdateRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(150)]
        public string Name { get; set; }
    }

    public class PublisherUpdateHandler : DbService<Publisher>, IRequestHandler<PublisherUpdateRequest, CommandResponse>
    {
        public PublisherUpdateHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(PublisherUpdateRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(p => p.Id != request.Id && p.Name == request.Name.Trim(), cancellationToken))
                return Error("Publisher with the same name already exists!");
            var entity = await DbSingleAsync(request.Id);
            if (entity is null)
                return Error("Publisher not found!");
            entity.Name = request.Name.Trim();
            await DbUpdateAsync(entity, cancellationToken);
            return Success(entity.Id, "Publisher updated successfully.");
        }
    }
}
