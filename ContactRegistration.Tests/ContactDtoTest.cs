using System.ComponentModel.DataAnnotations;
using TechChallangeSub.ContactRegistration.Api.Dtos.Request;

namespace TechChallangeSub.ContactRegistration.Tests
{
    public class ContactDtoTest
    {
        [Fact]
        public void PhoneNumber_RegexValidation_ShouldFailWhenPhoneNumberIsInvalid()
        {
            // Arrange
            var contact = new UpdateContactRequestDto()
            {
                Id = 1,
                Nome = "teste",
                Telefone = "78998888",
                EMail = "teste@teste.com",
                DDD = 16
            }; // Invalid format
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);

            // Act
            var isValid = Validator.TryValidateObject(contact, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(validationResults, v => v.ErrorMessage == "O telefone deve estar no formato 9XXXX-XXXX");
        }

        [Fact]
        public void UpdateContactRequestDto_PropertsValidation_ShouldPassWhenPhoneNumberIsValid()
        {
            // Arrange
            var contact = new UpdateContactRequestDto()
            {
                Id = 1,
                Nome = "teste",
                Telefone = "99999-9999",
                EMail = "teste@teste.com",
                DDD = 16
            }; // Valid format
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);

            // Act
            var isValid = Validator.TryValidateObject(contact, validationContext, validationResults, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);
        }

        [Fact]
        public void EMail_RegexValidation_ShouldFailWhenEMailIsInvalid()
        {
            // Arrange
            var contact = new UpdateContactRequestDto()
            {
                Id = 1,
                Nome = "teste",
                Telefone = "99999-9999",
                EMail = "testeteste.com",
                DDD = 16
            }; // Invalid format
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);

            // Act
            var isValid = Validator.TryValidateObject(contact, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(validationResults, v => v.ErrorMessage == "E-mail inválido");
        }

        [Fact]
        public void DDD_RegexValidation_ShouldFailWhenDDDIsInvalid()
        {
            // Arrange
            var contact = new UpdateContactRequestDto()
            {
                Id = 1,
                Nome = "teste",
                Telefone = "99999-9999",
                EMail = "teste@teste.com",
                DDD = 6
            }; // Invalid format
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);

            // Act
            var isValid = Validator.TryValidateObject(contact, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(validationResults, v => v.ErrorMessage == "O DDD deve estar no formato XX");
        }

        [Fact]
        public void DDD_RegexValidation_ShouldPassWhenDDDIsValid()
        {
            // Arrange
            var contact = new InsertContactRequestDto()
            {
                Nome = "teste",
                Telefone = "99999-9999",
                EMail = "teste@teste.com",
                DDD = 16
            }; // Valid format
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);

            // Act
            var isValid = Validator.TryValidateObject(contact, validationContext, validationResults, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);
        }

        [Fact]
        public void Name_StringLengthValidation_ShouldFailWhenNameIsTooShort()
        {
            // Arrange
            var contact = new InsertContactRequestDto()
            {
                Nome = "te",
                Telefone = "99999-9999",
                EMail = "teste@teste.com",
                DDD = 16
            }; ;
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);

            // Act
            var isValid = Validator.TryValidateObject(contact, validationContext, validationResults, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(validationResults, v => v.ErrorMessage == "O nome deve ter entre 3 e 200 caracteres");
        }

        [Fact]
        public void Name_StringLengthValidation_ShouldPassWhenNameIsValid()
        {
            // Arrange
            var contact = new InsertContactRequestDto()
            {
                Nome = "teste",
                Telefone = "99999-9999",
                EMail = "teste@teste.com",
                DDD = 16
            };
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(contact);

            // Act
            var isValid = Validator.TryValidateObject(contact, validationContext, validationResults, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(validationResults);
        }
    }
}
