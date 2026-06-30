using ProductApi.Data;
using ProductApi.Models;

namespace ProductApi.Services
{
    public class UserDbService : IUserService
    {
        private readonly AppDbContext _context;

        public UserDbService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<user> GetAll()
        {
            return _context.Users.ToList();
        }

        public user? GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.user_id == id);
        }

        public user Create(user newUser)
        {
            _context.Users.Add(newUser);
            _context.SaveChanges();
            return newUser;
        }

        public bool Update(int id, user updatedUser)
        {
            var existing = _context.Users.FirstOrDefault(u => u.user_id == id);
            if (existing is null) return false;

            existing.username = updatedUser.username;
            existing.password = updatedUser.password;
            existing.name = updatedUser.name;
            existing.role = updatedUser.role;
            existing.contact_info = updatedUser.contact_info;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _context.Users.FirstOrDefault(u => u.user_id == id);
            if (existing is null) return false;

            _context.Users.Remove(existing);
            _context.SaveChanges();
            return true;
        }
    }
}