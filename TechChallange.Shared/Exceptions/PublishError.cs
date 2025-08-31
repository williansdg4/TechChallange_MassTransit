namespace TechChallangeSub.Shared.Exceptions
{
    public class PublishError :Exception
    {
        public PublishError(string message = "Erro ao publicar a mensagem no Rabbit") 
            : base(message) { }
    }
}
