using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using BusinessLayer.Services;
using BusinessLayer.Services.Order;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using TestUtilities.MockedObjects;

namespace BusinessLayer.Tests.Services;

public class OrderServiceTests
{
    private DbContextOptions<SeminarDbContext> _dbContextOptions;
    private SeminarDbContext _dbContext;
    private IOrderService _orderService;

    public OrderServiceTests()
    {
        _dbContextOptions = MockedDBContext.GenerateNewInMemoryDBContextOptons();
        _dbContext = MockedDBContext.CreateFromOptions(_dbContextOptions);
        _orderService = new OrderService(_dbContext);
    }

    [Fact]
    public async Task GetOrders_ShouldReturnList()
    {
        var result = await _orderService.GetOrdersAsync();

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Count > 4);
    }

    [Fact]
    public async Task GetOrder_ExistingId_ShouldReturnTrue()
    {
        int orderId = 1;

        var result = await _orderService.GetOrderAsync(orderId);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id == orderId);
        Assert.True(result.UserId == 1);
    }

    [Fact]
    public async Task GetOrder_NonExistingId_ShouldReturnNull()
    {
        int orderId = 10;

        var result = await _orderService.GetOrderAsync(orderId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateOrder_ValidOrderCreateDTO_ShouldReturnOrderDTO()
    {
        var orderCreateDTO = new OrderCreateDTO() { UserId = 4 };

        var result = await _orderService.CreateOrderAsync(orderCreateDTO);

        // Assert
        Assert.NotNull(result.Item1);
        Assert.Equal(ResponseEnum.Ok, result.Item2);
        Assert.True(result.Item1.UserId.Equals(4));
    }
    
    [Fact]
    public async Task CreateOrder_InvalidUser_ShouldReturnNullAndInvalidResponse()
    {
        var orderCreateDTO = new OrderCreateDTO() { UserId = 10 };

        var result = await _orderService.CreateOrderAsync(orderCreateDTO);

        // Assert
        Assert.Null(result.Item1);
        Assert.Equal(ResponseEnum.Invalid, result.Item2);
    }
    
    [Fact]
    public async Task UpdateOrder_ExistingOrderCreateDTO_ShouldReturnUpdatedOrderDTO()
    {
        var orderCreateDTO = new OrderCreateDTO()
        {
            UserId = 2
        };

        var result = await _orderService.UpdateOrderAsync(1, orderCreateDTO);

        // Assert
        Assert.NotNull(result.Item1);
        Assert.Equal(ResponseEnum.Ok, result.Item2);
        Assert.True(result.Item1.UserId.Equals(2));
    }
    
    [Fact]
    public async Task UpdateOrder_NonExistingOrderId_ShouldReturnNullAndNotFoundResponse()
    {
        var orderCreateDTO = new OrderCreateDTO() { UserId = 3 };

        var result = await _orderService.UpdateOrderAsync(10, orderCreateDTO);

        // Assert
        Assert.Null(result.Item1);
        Assert.Equal(ResponseEnum.NotFound, result.Item2);
    }
    
    [Fact]
    public async Task UpdateOrder_InvalidUser_ShouldReturnNullAndInvalidResponse()
    {
        var orderCreateDTO = new OrderCreateDTO() { UserId = 10 };

        var result = await _orderService.UpdateOrderAsync(3, orderCreateDTO);

        // Assert
        Assert.Null(result.Item1);
        Assert.Equal(ResponseEnum.Invalid, result.Item2);
    }
    
    [Fact]
    public async Task DeleteOrder_ExistingId_ShouldReturnOk()
    {
        int orderId = 5;

        var result = await _orderService.DeleteOrderAsync(orderId);

        var order = await _orderService.GetOrderAsync(orderId);

        // Assert
        Assert.Null(order);
        Assert.Equal(ResponseEnum.Ok, result);
    }
    
    [Fact]
    public async Task DeleteOrder_NonExistingId_ShouldReturnNotFound()
    {
        int orderId = 10;

        var result = await _orderService.DeleteOrderAsync(orderId);

        // Assert
        Assert.Equal(ResponseEnum.NotFound, result);
    }
}