using System.ComponentModel.DataAnnotations;

namespace TechChallangeSub.ContactRegistration.Api.Dtos.Request
{
    public class ContactRequestDto
    {
        [Required(ErrorMessage = "É obrigatório informar o nome do contato!")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 200 caracteres")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "É obrigatório informar o telefone do contato!")]
        [RegularExpression(@"^9\d{4}-\d{4}$", ErrorMessage = "O telefone deve estar no formato 9XXXX-XXXX")]
        public required string Telefone { get; set; }

        [Required(ErrorMessage = "É obrigatório informar o endereço de e-mail do contato!")]
        [RegularExpression(@"^[a-z0-9.]+@[a-z0-9]+\.[a-z]+(\.[a-z]+)?$", ErrorMessage = "E-mail inválido")]
        public required string EMail { get; set; }

        [Required(ErrorMessage = "É obrigatório informar um DDD válido!")]
        [RegularExpression(@"^\d{2}$", ErrorMessage = "O DDD deve estar no formato XX")]
        public int DDD { get; set; }
    }
}
