using TechChallangeSub.Shared.Entities;

namespace TechChallangeSub.ContactConsumer.Application.Repositories
{
    public interface IContactConsumerRepository
    {
        Task CreateContact(Contact contact);
        Task UpdateContact(Contact contact);
        Task DeleteContact(int id);
    }
}
