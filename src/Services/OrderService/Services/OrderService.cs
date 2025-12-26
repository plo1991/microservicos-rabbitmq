using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using OrderService.Messaging;

namespace OrderService.Services;

public class OrderService : IOrderService
{
    private readonly OrderDbContext _context;
    private readonly IMessagePublisher _messagePublisher;

    public OrderService(OrderDbContext context, IMessagePublisher messagePublisher)
    {
        _context = context;
        _messagePublisher = messagePublisher;
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _context.Orders
            .Include(o => o.Items)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
    {
        return await _context.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .ToListAsync();
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        order.TotalAmount = order.Items.Sum(i => i.Price * i.Quantity);
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        await _messagePublisher.PublishAsync("order.created", new
        {
            OrderId = order.Id,
            UserId = order.UserId,
            TotalAmount = order.TotalAmount,
            Items = order.Items.Select(i => new
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price
            })
        });

        return order;
    }

    public async Task<bool> UpdateOrderStatusAsync(int id, string status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return false;

        order.Status = status;
        await _context.SaveChangesAsync();

        await _messagePublisher.PublishAsync("order.status.updated", new
        {
            OrderId = id,
            Status = status
        });

        return true;
    }
}

