using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TechChallangeSub.ContactRegistration.Api.Dtos.Request;
using TechChallangeSub.ContactRegistration.Application.Usecases;
using TechChallangeSub.Shared.Dtos.Event;

namespace TechChallangeSub.ContactRegistration.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactRegistrationController(IMapper _mapper, IContactRegistrationUsecase _usecase) : ControllerBase
    {
        /// <summary>
        /// Insere um contato
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] InsertContactRequestDto model)
        {
            var eventMessage = _mapper.Map<InsertContactEventDto>(model);
            await _usecase.Insert(eventMessage);
            return Ok();
        }

        /// <summary>
        /// Atualiza um contato
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateContactRequestDto model)
        {
            var eventMessage = _mapper.Map<UpdateContactEventDto>(model);
            await _usecase.Update(eventMessage);
            return Ok();
        }

        /// <summary>
        /// Deleta um contato
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeleteContactRequestDto model)
        {
            var eventMessage = _mapper.Map<DeleteContactEventDto>(model);
            await _usecase.Delete(eventMessage);
            return Ok();
        }

        /// <summary>
        /// Retorna todos contatos
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetContact()
        {
            var response = _usecase.GetAll();

            return Ok(response);
        }
    }
}
