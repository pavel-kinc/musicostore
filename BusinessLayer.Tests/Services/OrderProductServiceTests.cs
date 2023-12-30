using BusinessLayer.DTOs;
using BusinessLayer.Helpers;
using BusinessLayer.Services;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using TestUtilities.MockedObjects;
using Xunit.Abstractions;

namespace BusinessLayer.Tests.Services;

public class OrderProductServiceTests
{
    private readonly ITestOutputHelper _testOutputHelper;
    private DbContextOptions<SeminarDbContext> _dbContextOptions;
    private SeminarDbContext _dbContext;
    private IOrderProductService _orderProductService;

    public OrderProductServiceTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        _dbContextOptions = MockedDBContext.GenerateNewInMemoryDBContextOptons();
        _dbContext = MockedDBContext.CreateFromOptions(_dbContextOptions);
        _orderProductService = new OrderProductService(_dbContext);
    }
    
    [Fact]
    public async Task GetProductOrders_ShouldReturnList()
    {
        var result = await _orderProductService.GetProductOrdersAsync();
        
        // Assert
        Assert.NotNull(result);
        Assert.True(result.Count > 4);
    }
    
    [Fact]
    public async Task GetOrderProduct_ExistingIds_ShouldReturnOrderProductDetailDTO()
    {
        int orderId = 1;
        int productId = 1;

        var result = await _orderProductService.GetOrderProductAsync(orderId, productId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(orderId, result.OrderId);
        Assert.Equal(productId, result.ProductId);
    }
    
    [Fact]
    public async Task GetOrderProduct_NonExistingIds_ShouldReturnNull()
    {
        int orderId = 10;
        int productId = 10;

        var result = await _orderProductService.GetOrderProductAsync(orderId, productId);

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task GetOrderProduct_NonExistingProductId_ShouldReturnNull()
    {
        int orderId = 1;
        int productId = 10;

        var result = await _orderProductService.GetOrderProductAsync(orderId, productId);

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task GetOrderProduct_NonExistingOrderId_ShouldReturnNull()
    {
        int orderId = 10;
        int productId = 1;

        var result = await _orderProductService.GetOrderProductAsync(orderId, productId);

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task CreateOrderProduct_ValidOrderProductCreateDTO_ShouldReturnOrderProductDetailDTO()
    {
        var orderProductCreateDTO = new OrderProductCreateDTO() { OrderId = 1, ProductId = 3, ProductPrice = 50.0, Amount = 3 };

        var result = await _orderProductService.CreateOrderProductAsync(orderProductCreateDTO);

        // Assert
        Assert.NotNull(result.Item1);
        Assert.Equal(ResponseEnum.Ok, result.Item2);
    }
    
    [Fact]
    public async Task CreateOrderProduct_InvalidOrder_ShouldReturnNullAndNotFoundResponse()
    {
        var orderProductCreateDTO = new OrderProductCreateDTO() { OrderId = 10, ProductId = 2, ProductPrice = 50.0, Amount = 3 };

        var result = await _orderProductService.CreateOrderProductAsync(orderProductCreateDTO);

        // Assert
        Assert.Null(result.Item1);
        Assert.Equal(ResponseEnum.NotFound, result.Item2);
    }
    
    [Fact]
    public async Task CreateOrderProduct_InvalidProduct_ShouldReturnNullAndNotFoundResponse()
    {
        var orderProductCreateDTO = new OrderProductCreateDTO() { OrderId = 1, ProductId = 10, ProductPrice = 50.0, Amount = 3 };

        var result = await _orderProductService.CreateOrderProductAsync(orderProductCreateDTO);

        // Assert
        Assert.Null(result.Item1);
        Assert.Equal(ResponseEnum.NotFound, result.Item2);
    }
    
    [Fact]
    public async Task CreateOrderProduct_ExistingOrderProduct_ShouldReturnNullAndBadRequestResponse()
    {
        // Assuming there is already an order product with OrderId = 6 and ProductId = 1
        var orderProductCreateDTO = new OrderProductCreateDTO() { OrderId = 1, ProductId = 1, ProductPrice = 10.0, Amount = 2 };

        var result = await _orderProductService.CreateOrderProductAsync(orderProductCreateDTO);

        // Assert
        Assert.Null(result.Item1);
        Assert.Equal(ResponseEnum.BadRequest, result.Item2);
    }
    
    [Fact]
    public async Task UpdateOrderProduct_ExistingIds_ShouldReturnUpdatedOrderProductDetailDTO()
    {
        int orderId = 1;
        int productId = 1;

        var orderProductCreateDTO = new OrderProductCreateDTO() { OrderId = orderId, ProductId = productId, ProductPrice = 15.0, Amount = 5 };

        var result = await _orderProductService.UpdateOrderProductAsync(orderId, productId, orderProductCreateDTO);

        // Assert
        Assert.NotNull(result.Item1);
        Assert.Equal(ResponseEnum.Ok, result.Item2);
        Assert.Equal(orderProductCreateDTO.ProductPrice, result.Item1.ProductPrice);
        Assert.Equal(orderProductCreateDTO.Amount, result.Item1.Amount);
        
        var orderProduct = await _dbContext.OrderProducts
            .Include(op => op.Product)
            .Where(op => op.OrderId == orderId && op.ProductId == productId)
            .FirstOrDefaultAsync();
        
        Assert.NotNull(orderProduct);
        Assert.Equal(orderProductCreateDTO.ProductPrice, orderProduct.ProductPrice);
        Assert.Equal(orderProductCreateDTO.Amount, orderProduct.Amount);
    }
    
    [Fact]
    public async Task UpdateOrderProduct_NonExistingIds_ShouldReturnNullAndNotFoundResponse()
    {
        int orderId = 10;
        int productId = 10;

        var orderProductCreateDTO = new OrderProductCreateDTO() { OrderId = orderId, ProductId = productId, ProductPrice = 15.0, Amount = 5 };

        var result = await _orderProductService.UpdateOrderProductAsync(orderId, productId, orderProductCreateDTO);

        // Assert
        Assert.Null(result.Item1);
        Assert.Equal(ResponseEnum.NotFound, result.Item2);
    }
    
    [Fact]
    public async Task DeleteOrderProduct_ExistingIds_ShouldReturnOk()
    {
        int orderId = 1;
        int productId = 1;

        var result = await _orderProductService.DeleteOrderProductAsync(orderId, productId);

        // Assert
        Assert.Equal(ResponseEnum.Ok, result);
        
        var orderProduct = await _dbContext.OrderProducts
            .Include(op => op.Product)
            .Where(op => op.OrderId == orderId && op.ProductId == productId)
            .FirstOrDefaultAsync();
        
        Assert.Null(orderProduct);
    }
    
    [Fact]
    public async Task DeleteOrderProduct_NonExistingIds_ShouldReturnNotFound()
    {
        int orderId = 10;
        int productId = 10;

        var result = await _orderProductService.DeleteOrderProductAsync(orderId, productId);

        // Assert
        Assert.Equal(ResponseEnum.NotFound, result);
    }
}