using MenuApi.Entities;
using MenuApi.Models.Requests;
using MenuApi.Models.Responses;
using MenuApi.Repositories.Interfaces;
using MenuApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace MenuApi.Services.Implementations;

public class UserService(IUserRepository userRepository, ITokenService tokenService) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ITokenService _tokenService = tokenService;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public List<UserResponse> GetAll()
    {
        return _userRepository.GetAll().Select(ToResponse).ToList();
    }

    public UserResponse? GetById(int id)
    {
        var user = _userRepository.GetById(id);
        if (user is null) return null;
        return ToResponse(user);
    }

    public UserResponse? Register(RegisterRequest request)
    {
        if (_userRepository.GetByEmail(request.Email) is not null) return null;

        var user = new User
        {
            RestaurantName = request.RestaurantName,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Address = request.Address,
            PhoneNumber = request.PhoneNumber,
            ImageUrl = request.ImageUrl
        };
        user.Password = _passwordHasher.HashPassword(user, request.Password);

        return ToResponse(_userRepository.Create(user));
    }

    public string? Login(LoginRequest request)
    {
        var user = _userRepository.GetByEmail(request.Email);
        if (user is null) return null;

        var result = _passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);
        if (result == PasswordVerificationResult.Failed) return null;

        return _tokenService.GenerateToken(user);
    }

    public UserResponse? Update(int id, UpdateUserRequest request)
    {
        var user = _userRepository.GetById(id);
        if (user is null) return null;

        user.RestaurantName = request.RestaurantName;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Address = request.Address;
        user.PhoneNumber = request.PhoneNumber;
        user.ImageUrl = request.ImageUrl;
        _userRepository.Update(user);

        return ToResponse(user);
    }

    public bool Delete(int id)
    {
        var user = _userRepository.GetById(id);
        if (user is null) return false;

        _userRepository.Delete(user);
        return true;
    }

    private static UserResponse ToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            RestaurantName = user.RestaurantName,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Address = user.Address,
            PhoneNumber = user.PhoneNumber,
            ImageUrl = user.ImageUrl
        };
    }
}
