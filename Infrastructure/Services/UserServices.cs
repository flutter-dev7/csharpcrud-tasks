using System;
using Domain.Entities;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class UserServices : IUserServices
{
    private List<User> _users = new List<User>();
    public void CreateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.FirstName))
        {
            System.Console.WriteLine("First name is required");
            return;
        }
        if (!user.Email.Contains("@gmail.com"))
        {
            System.Console.WriteLine("Email is not valid format!");
            return;
        }
        user.Id = _users.Count() + 1;
        _users.Add(user);
    }
    public void DeleteUser(User user)
    {
        var existingUser = _users.Find(user => user.Id == user.Id);
        if (existingUser == null)
        {
            System.Console.WriteLine("User not found");
            return;
        }
        _users.Remove(user);
    }

    public User? GetUser(int id)
    {
        User? user = _users.Find(user => user.Id == id);
        return user;
    }

    public List<User> GetUsers()
    {
        return _users;
    }

    public void UpdateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.FirstName))
        {
            System.Console.WriteLine("First name is required");
            return;
        }
        if (!user.Email.Contains("@gmail.com"))
        {
            System.Console.WriteLine("Email is not valid format!");
            return;
        }
        var existingUser = _users.Find(user => user.Id == user.Id);
        if (existingUser == null)
        {
            System.Console.WriteLine("User not found");
            return;
        }
        existingUser.FirstName = user.FirstName;
        existingUser.LastName = user.LastName;
        existingUser.DateBirthd = user.DateBirthd;
        existingUser.Email = user.Email;
    }
}
