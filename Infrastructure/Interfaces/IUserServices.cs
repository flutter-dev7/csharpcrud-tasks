using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IUserServices
{
    List<User> GetUsers();
    User? GetUser(int id);
    void CreateUser(User user);
    void UpdateUser(User user);
    void DeleteUser(User user);
}
