using Microsoft.EntityFrameworkCore;
using TechChallangeSub.ContactConsumer.Application.Repositories;
using TechChallangeSub.Shared.Context;
using TechChallangeSub.Shared.Entities;

namespace TechChallangeSub.ContactConsumer.Infrastructure.Repositories
{
    public class ContactConsumerRepository : IContactConsumerRepository
    {
        private readonly IApplicationDbContext _context;
        public ContactConsumerRepository(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateContact(Contact contact)
        {
            contact.DataCriacao = DateTime.Now;
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateContact(Contact contact)
        {
            contact.DataCriacao = DateTime.Now;
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteContact(int id)
        {
            await _context.Contacts
                .Where(d => d.Id == id)
                .ExecuteDeleteAsync();
        }
    }
}
