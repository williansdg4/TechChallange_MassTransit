namespace TechChallangeSub.ContactRegistration.Infrastructure.Configuration
{
    public class ApplicationVariables
    {
        public class RabbitMqSettings
        {
            public string RabbitHostName { get; set; }
            public string RabbitPort { get; set; }
            public string RabbitUsername { get; set; }
            public string RabbitPassword { get; set; }
            public string RabbitVirtualHost { get; set; }

            public QueueSettings Deleted { get; set; }
            public QueueSettings Updated { get; set; }
            public QueueSettings Inserted { get; set; }
        }

        public class QueueSettings
        {
            public string QueueName { get; set; }
            public string Exchange { get; set; }
            public string RoutingKey { get; set; }
            public int ThreadCount { get; set; }
            public int Retries { get; set; }
            public int AwaitTime { get; set; }
        }
    }
}
