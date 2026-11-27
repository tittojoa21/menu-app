using MenuApi.Entities;

namespace MenuApi.Repositories.Interfaces;

public interface IUserRepository
{
    List<User> GetAll();
    User? GetById(int id);
    User? GetByEmail(string email);
    User Create(User user);
    void Update(User user);
    void Delete(User user);
}
