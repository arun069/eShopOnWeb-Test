using System;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Messaging.ServiceBus;

namespace Microsoft.eShopWeb.ApplicationCore.Services;

public class OrderItemsReserverWIthServiceBus
{
    public async Task ReserveItemsAsync(OrderModel payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        await using var client = new ServiceBusClient(
            "OrderMessageTest.servicebus.windows.net",
            new DefaultAzureCredential());
        await using var sender = client.CreateSender("orderreservationqueue");

        var message = new ServiceBusMessage(BinaryData.FromObjectAsJson(payload))
        {
            ContentType = "application/json"
        };

        await sender.SendMessageAsync(message);
        Console.WriteLine($"Reservation for order {payload.OrderId}, item {payload.ItemId} has been published to the queue.");
    }
}
