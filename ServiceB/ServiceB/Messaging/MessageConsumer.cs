using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace ServiceB.Messaging
{
    public class MessageConsumer
    {
        public void Start()
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost"
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: "events.newMessage",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var msg = Encoding.UTF8.GetString(body);

                Console.WriteLine($"[ServiceB] Received: {msg}");
            };

            channel.BasicConsume(
                queue: "events.newMessage",
                autoAck: true,
                consumer: consumer);

            Console.WriteLine("ServiceB is listening for events...");
        }
    }
}
