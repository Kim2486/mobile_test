using ProductApi.Models;

namespace ProductApi.Services
{
    public interface IUserService
    {
        IEnumerable<user> GetAll();
        user? GetById(int id);
        user Create(user newUser);
        bool Update(int id, user updatedUser);
        bool Delete(int id);
    }
}