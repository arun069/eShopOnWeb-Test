using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ardalis.GuardClauses;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Specifications;

namespace Microsoft.eShopWeb.ApplicationCore.Services;

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _orderRepository;
    private readonly IUriComposer _uriComposer;
    private readonly IRepository<Basket> _basketRepository;
    private readonly IRepository<CatalogItem> _itemRepository;

    private readonly OrderItemsReserverService _orderItemsReserverService;
    private readonly OrderItemsReserverWIthServiceBus _orderItemsReserverWIthServiceBus;
    public OrderService(IRepository<Basket> basketRepository,
        IRepository<CatalogItem> itemRepository,
        IRepository<Order> orderRepository,
        IUriComposer uriComposer,
        OrderItemsReserverService orderItemsReserverService,
        OrderItemsReserverWIthServiceBus orderItemsReserverWIthServiceBus)
    {
        _orderRepository = orderRepository;
        _uriComposer = uriComposer;
        _basketRepository = basketRepository;
        _itemRepository = itemRepository;
        _orderItemsReserverService = orderItemsReserverService;
        _orderItemsReserverWIthServiceBus = orderItemsReserverWIthServiceBus;
    }

    public async Task CreateOrderAsync(int basketId, Address shippingAddress)
    {
        var basketSpec = new BasketWithItemsSpecification(basketId);
        var basket = await _basketRepository.FirstOrDefaultAsync(basketSpec);

        Guard.Against.Null(basket, nameof(basket));
        Guard.Against.EmptyBasketOnCheckout(basket.Items);

        var catalogItemsSpecification = new CatalogItemsSpecification(basket.Items.Select(item => item.CatalogItemId).ToArray());
        var catalogItems = await _itemRepository.ListAsync(catalogItemsSpecification);

        var items = basket.Items.Select(basketItem =>
        {
            var catalogItem = catalogItems.First(c => c.Id == basketItem.CatalogItemId);
            var itemOrdered = new CatalogItemOrdered(catalogItem.Id, catalogItem.Name, _uriComposer.ComposePicUri(catalogItem.PictureUri));
            var orderItem = new OrderItem(itemOrdered, basketItem.UnitPrice, basketItem.Quantity);
            return orderItem;
        }).ToList();

        var order = new Order(basket.BuyerId, shippingAddress, items);

        await _orderRepository.AddAsync(order);

        // Teporary implementation for practice
        var payload = new List<OrderModel>();
        foreach (var basketItem in order.OrderItems)
        {
            var oderItem = new OrderModel()
            {
                UserId = order.BuyerId,
                ShippingAddress = order.ShipToAddress.ToAddressString(),
                OrderId = order.Id,

                ItemId = basketItem.Id,
                ItemName = basketItem.ItemOrdered.ProductName,
                Quantity = basketItem.Units,
                Price = basketItem.UnitPrice,
                Created = order.OrderDate.DateTime

            };
            var oderItemCosmos = new OrderModelCosmos()
            {
                userid = order.BuyerId,
                shippingAddress = order.ShipToAddress.ToAddressString(),
                orderid = order.Id,

                itemid = basketItem.Id,
                itemname = basketItem.ItemOrdered.ProductName,
                quantity = basketItem.Units,
                price = basketItem.UnitPrice,
                totalprice = basketItem.UnitPrice * basketItem.Units,
                created = order.OrderDate.ToString("o")

            };


             
            var task1 = _orderItemsReserverWIthServiceBus.ReserveItemsAsync(oderItem);
            var task2 = _orderItemsReserverService.ReserveItemsAsync(oderItemCosmos);
            await Task.WhenAll(task1, task2);

        }
    }
}
