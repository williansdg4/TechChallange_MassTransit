using Microsoft.Extensions.Options;
using TechChallange.Shared.Dtos.Output;
using TechChallangeSub.ContactRegistration.Application.Repositories;
using TechChallangeSub.ContactRegistration.Infrastructure.MessageBus;
using TechChallangeSub.Shared.Context;
using TechChallangeSub.Shared.Dtos.Event;
using TechChallangeSub.Shared.Exceptions;
using static TechChallangeSub.ContactRegistration.Infrastructure.Configuration.ApplicationVariables;

namespace TechChallangeSub.ContactRegistration.Infrastructure.Repositories
{
    public class ContactRegistrationRepository
        (IEventPublisher _eventPublisher, IOptions<RabbitMqSettings> _settings, IApplicationDbContext _context) : IContactRegistrationRepository
    {
        public async Task Delete(DeleteContactEventDto eventMessage)
        {
            try
            {
                var queue = _settings.Value.Deleted.QueueName;
                var routingKey = _settings.Value.Deleted.RoutingKey;
                await _eventPublisher.PublishAsync(eventMessage, queue, routingKey);
            }
            catch (Exception)
            {
                throw new PublishError();
            }
            
        }

        public async Task Insert(InsertContactEventDto eventMessage)
        {
            try
            {
                var queue = _settings.Value.Inserted.QueueName;
                var routingKey = _settings.Value.Inserted.RoutingKey;
                await _eventPublisher.PublishAsync(eventMessage, queue, routingKey);
            }
            catch (Exception e)
            {
                throw new PublishError();
            }
            
        }

        public async Task Update(UpdateContactEventDto eventMessage)
        {
            try
            {
                var queue = _settings.Value.Updated.QueueName;
                var routingKey = _settings.Value.Updated.QueueName;
                await _eventPublisher.PublishAsync(eventMessage, queue, routingKey);
            }
            catch (Exception)
            {
                throw new PublishError();
            }
        }

        public List<ContactOutputDto> GetAll()
        {
            try
            {
                var contacts = _context.Contacts
                .Select(c => new ContactOutputDto
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Telefone = c.Telefone,
                    EMail = c.EMail,
                    DDD = c.DDD,
                })
                .ToList();
                return contacts;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
