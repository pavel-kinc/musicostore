using Infrastructure.Models;

namespace Infrastructure.Repository;

public class ManufacturerRepository : IRepository<Manufacturer>
{
    private readonly string _parentPath;
    private readonly List<Manufacturer> _buffer = new();

    public ManufacturerRepository(string parentPath)
    {
        _parentPath = parentPath;
    }

    public void Add(Manufacturer entity)
    {
        _buffer.Add(entity);
    }

    public void Delete(Manufacturer entity)
    {
        _buffer.Remove(entity);
    }

    public Manufacturer? GetById(int id)
    {
        return GetAll().FirstOrDefault(manufacturer => manufacturer.Id == id);
    }

    public IEnumerable<Manufacturer> GetAll()
    {
        // var persistedImages = Directory.GetFiles(_parentPath)
        //     .Select(filePath =>
        //     {
        //         var data = File.ReadAllBytes(filePath);
        //         return new Image { Id = GetImageIdFromFilePath(filePath), Data = data, FilePath = filePath };
        //     });
        //
        // return persistedImages.Concat(_buffer);
        throw new NotImplementedException();
    }

    public void SaveChanges()
    {
        // foreach (var image in _buffer)
        // {
        //     var filePath = Path.Combine(_parentPath, GetFilePathFromImageId(image.Id));
        //     File.WriteAllBytes(filePath, image.Data);
        // }
        // _buffer.Clear();
        throw new NotImplementedException();
    }
}