using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.eShopWeb.ApplicationCore.Services;

public class OrderItemsReserverService
{
    private readonly HttpClient _httpClient;

    public OrderItemsReserverService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task ReserveItemsAsync(List<OrderModel> payload)
    {
        try
        {
            // Sends a POST request to the reservation endpoint
            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync("api/ReserveOrder?code=CUgf4jE8ddK44e9KrD_ikX88Ds4mm9d4gPFM_-e6kRr4AzFugNBMJA==", payload);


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
            // response.EnsureSuccessStatusCode();

            // Deserializes and returns the response content
            // return await response.Content.ReadFromJsonAsync<ReservationResponse>();
        }
        catch (Exception ex)
        {

            //throw;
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


