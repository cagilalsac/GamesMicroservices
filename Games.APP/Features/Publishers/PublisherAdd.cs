using CORE.Domain;
using CORE.Models;
using CORE.Services;
using Games.APP.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Games.APP.Features.Publishers
{
    public class PublisherAddRequest : Record, IRequest<CommandResponse>
    {
        [Required, StringLength(150)]
        public string Name { get; set; }
    }

    public class PublisherAddHandler : DbService<Publisher>, IRequestHandler<PublisherAddRequest, CommandResponse>
    {
        public PublisherAddHandler(DbContext db) : base(db)
        {
        }

        public async Task<CommandResponse> Handle(PublisherAddRequest request, CancellationToken cancellationToken)
        {
            if (await DbQuery().AnyAsync(p => p.Name == request.Name.Trim(), cancellationToken))
                return Error("Publisher with the same name already exists!");
            var entity = new Publisher
            {
                Name = request.Name.Trim()
            };
            await DbAddAsync(entity, cancellationToken);
            return Success(entity.Id, "Publisher added successfully.");
        }
    }
}
