using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Microsoft.eShopWeb.ApplicationCore.Services;

public class OrderItemsReserverService
{
    private readonly HttpClient _httpClient;

    public OrderItemsReserverService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task ReserveItemsAsync(OrderModelCosmos payload)
    {
        try
        {
            // Sends a POST request to the reservation endpoint
            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync("/api/ReserveOrderCosmos?code=a0wX3EGzz22KaIUeHPYPgyJAdty56k46N7cXx1RG-akfAzFuOIjbKw==", payload);


            string responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Reservation API failed. " +
                    $"Status: {(int)response.StatusCode} " +
                    $"{response.StatusCode}. " +
                    $"Response: {responseBody}");
            }

            // Throws an exception if the status code indicates failure (outside 200-299)
            response.EnsureSuccessStatusCode();

            // Deserializes and returns the response content
            // return await response.Content.ReadFromJsonAsync<ReservationResponse>();

        }
        catch (Exception ex)
        {

            throw;
        }

    }
}


public class OrderModel
{
    public string? UserId { get; set; }
    public string? ShippingAddress { get; set; }
    public int OrderId { get; set; }

    public int ItemId { get; set; }
    public string? ItemName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime Created { get; set; }
}

public class OrderModelCosmos
{
    public string id { get; set; }

    public string userid { get; set; }

    public string shippingAddress { get; set; }

    public int orderid { get; set; }

    public int itemid { get; set; }

    public string itemname { get; set; }

    public int quantity { get; set; }

    public decimal price { get; set; }

    public decimal totalprice { get; set; }

    public string created { get; set; }

}


