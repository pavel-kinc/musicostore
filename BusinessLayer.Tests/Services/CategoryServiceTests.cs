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
        Console.WriteLine("a");
    }
    
    [Fact]
    public async Task CreateCategory_ShouldReturnCategory()
    {
        string name = "NewCategory";
        var category = new CategoryDTO() { Name = name };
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
    public async Task GetCategories_ShouldReturnList()
    {
        var result = await _categoryService.GetCategoriesAsync(null);

        // Assert

        Assert.True(result != null);
        Assert.True(result.Count > 4);
    }
    
    [Fact]
    public async Task DeleteCategory_ShouldReturnTrue()
    {
        var categoryId = 2;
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
    public async Task UpdateCategory_InvalidId()
    {
        var categoryId = 10;
        string name = "UpdatedCategory";

        var updatedCategory = new CategoryDTO() { Id = categoryId, Name = name };
        var result = await _categoryService.UpdateCategoryAsync(updatedCategory);
        Assert.True(result == null);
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
    public async Task DeleteCategory_NonExistentId_ShouldReturnNotFound()
    {
        int categoryId = 10;

        var result = await _categoryService.DeleteCategoryByIdAsync(categoryId);

        // Assert
        Assert.Equal(Helpers.ResponseEnum.NotFound, result);
    }
    
    [Fact]
    public async Task DeleteCategory_ProductsExist_ShouldReturnBadRequest()
    {
        // Assuming there is a product associated with Category Id 1
        // int categoryIdWithProducts = 1;
        //
        // var result = await _categoryService.DeleteCategoryByIdAsync(categoryIdWithProducts);
        //
        // // Assert
        // Assert.Equal(Helpers.ResponseEnum.BadRequest, result);
        // TODO
    }
}