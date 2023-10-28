using Infrastructure.Models;

namespace Infrastructure.Repository;

public class UserRepository : IRepository<User>
{
    private readonly string _parentPath;
    private readonly List<User> _buffer = new();

    public UserRepository(string parentPath)
    {
        _parentPath = parentPath;
    }

    public void Add(User entity)
    {
        _buffer.Add(entity);
    }

    public void Delete(User entity)
    {
        _buffer.Remove(entity);
    }

    public User? GetById(int id)
    {
        return GetAll().FirstOrDefault(user => user.Id == id);
    }

    public IEnumerable<User> GetAll()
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