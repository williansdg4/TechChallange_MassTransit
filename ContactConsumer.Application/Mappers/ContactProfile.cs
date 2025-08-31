using AutoMapper;
using TechChallangeSub.Shared.Dtos.Event;
using TechChallangeSub.Shared.Entities;

namespace TechChallangeSub.ContactConsumer.Application.Mappers
{
    public class ContactProfile : Profile
    {
        public ContactProfile() 
        {
            CreateMap<ContactEventDto, Contact>();
            CreateMap<InsertContactEventDto, Contact>();
            CreateMap<UpdateContactEventDto, Contact>();
        }
    }
}
