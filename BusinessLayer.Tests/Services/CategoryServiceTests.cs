using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using TestUtilities.MockedObjects;

namespace BusinessLayer.Tests.Services;

public class CategoryServiceTests
{
    private DbContextOptions<SeminarDbContext> _dbContextOptions;
    private SeminarDbContext _dbContext;
    private ICategoryService _categoryService;

    public CategoryServiceTests()
    {
        _dbContextOptions = MockedDBContext.GenerateNewInMemoryDBContextOptons();
        _dbContext = MockedDBContext.CreateFromOptions(_dbContextOptions);
        _categoryService = new CategoryService(_dbContext);
    }
    
    [Fact]
    public async Task CreateCategory_ShouldReturnCategory()
    {
        string name = "NewCategory";
        var category = new CategoryRequestDTO() { Name = name };
        var result = await _categoryService.CreateCategoryAsync(category);

        // Assert

        Assert.True(result != null);
        Assert.True(result.Name.Equals(name));
    }
    
    [Fact]
    public async Task GetCategory_ShouldReturnTrue()
    {
        int categoryId = 1;

        var result = await _categoryService.GetCategoryAsync(categoryId);

        // Assert

        Assert.True(result != null);
        Assert.True(result.Name.Equals("Instruments"));
    }
    
    [Fact]
    public async Task GetCategory_InvalidId_ShouldReturnNull()
    {
        int categoryId = 10;

        var result = await _categoryService.GetCategoryAsync(categoryId);

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task GetCategory_WithProduct_ShouldReturnTrue()
    {
        int categoryId = 2;

        var result = await _categoryService.GetCategoryAsync(categoryId);

        // Assert

        Assert.True(result != null);
        Assert.True(result.Name.Equals("Accessories"));
    }
    
    [Fact]
    public async Task GetCategories_ShouldReturnList()
    {
        var result = await _categoryService.GetCategoriesAsync(null);

        // Assert

        Assert.True(result != null);
        Assert.True(result.Count > 4);
    }
    
    [Fact]
    public async Task DeleteCategory_NoProducts_ShouldReturnTrue()
    {
        var categoryId = 1;
        var category = await _dbContext.Categories
            .AsNoTracking()
            .Where(x => x.Id == categoryId)
            .FirstOrDefaultAsync();

        Assert.True(category != null);

        var result = await _categoryService.DeleteCategoryByIdAsync(categoryId);
        Assert.True(result == Helpers.ResponseEnum.Ok);

        var categoryDeleted = await _dbContext.Categories
            .AsNoTracking()
            .Where(x => x.Id == categoryId)
            .FirstOrDefaultAsync();
        Assert.True(categoryDeleted == null);
    }
    
    [Fact]
    public async Task DeleteCategory_ProductsExist_ShouldReturnBadRequest()
    {
        int categoryIdWithProducts = 2;
        
        var result = await _categoryService.DeleteCategoryByIdAsync(categoryIdWithProducts);
        
        // Assert
        Assert.Equal(Helpers.ResponseEnum.BadRequest, result);
    }
    
    [Fact]
    public async Task DeleteCategory_NonExistentId_ShouldReturnNotFound()
    {
        int categoryId = 10;

        var result = await _categoryService.DeleteCategoryByIdAsync(categoryId);

        // Assert
        Assert.Equal(Helpers.ResponseEnum.NotFound, result);
    }
    
    [Fact]
    public async Task UpdateCategory_InvalidId()
    {
        var categoryId = 10;
        string name = "UpdatedCategory";

        var updatedCategory = new CategoryRequestDTO() { Name = name };
        var result = await _categoryService.UpdateCategoryAsync(categoryId, updatedCategory);
        Assert.Null(result);
    }
    
    [Fact]
    public async Task UpdateCategory_ValidId_ShouldReturnTrue()
    {
        var categoryId = 3;
        string name = "UpdatedCategory";
        
        var updatedCategory = new CategoryRequestDTO() { Name = name };
        var result = await _categoryService.UpdateCategoryAsync(categoryId,updatedCategory);
        
        // Assert

        Assert.NotNull(result);
        Assert.Equal(name, result.Name);
    }
}