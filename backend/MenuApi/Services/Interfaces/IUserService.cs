using MenuApi.Models.Requests;
using MenuApi.Models.Responses;

namespace MenuApi.Services.Interfaces;

public interface IUserService
{
    List<UserResponse> GetAll();
    UserResponse? GetById(int id);
    UserResponse? Register(RegisterRequest request);
    string? Login(LoginRequest request);
    UserResponse? Update(int id, UpdateUserRequest request);
    bool Delete(int id);
}
