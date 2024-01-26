namespace MusicoStore.MVC;

public static class Constants
{
    public const string CategoryCacheKey = "CategoryDetail_";
    public const string ManufacturerCacheKey = "ManufacturerDetail_";
    public const string OrderCacheKey = "OrderDetail_";
    public const string ProductCacheKey = "ProductDetail_";
    public const string UserCacheKey = "UserDetail_";
    
    // Cache expiration time in minutes
    public const int CacheTime = 10;
}