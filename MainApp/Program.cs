using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;

IUserServices userServices = new UserServices();
while (true)
{
    System.Console.WriteLine("Get all users: 1");
    System.Console.WriteLine("Get user by id: 2");
    System.Console.WriteLine("Add new user: 3");
    System.Console.WriteLine("Update user: 4");
    System.Console.WriteLine("Delete user: 5");
    System.Console.WriteLine("Exit: 0");
    System.Console.Write("Eneter your choice: ");
    var choice = Convert.ToInt32(Console.ReadLine());
    switch (choice)
    {
        case 0:
            return;
        case 1:
            GetUsers();
            break;
        case 2:
            GetUser();
            break;
        case 3:
            CreateUser();
            break;
        case 4:
            UpdateUser();
            break;
        case 5:
            DeleteUser();
            break;
        default:
            break;
    }
}

void GetUsers()
{
    var users = userServices.GetUsers();
    foreach (var user in users)
    {
        System.Console.WriteLine($"FirstName: {user.FirstName}, LastName: {user.LastName}, DateBirtd: {user.DateBirthd}, Email: {user.Email}");
    }
}

void GetUser()
{
    Console.Write("Enter id: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var user = userServices.GetUser(id);
    System.Console.WriteLine($"FirstName: {user!.FirstName}, LastName: {user.LastName}, DateBirtd: {user.DateBirthd}, Email: {user.Email}");
}

void CreateUser()
{
    System.Console.Write("Enter your FirstName: ");
    string firstName = Console.ReadLine()!;
    System.Console.Write("Enter your LastName: ");
    string lastName = Console.ReadLine()!;
    System.Console.Write("Enter your DateBirthd: ");
    DateTime dateBirtd = Convert.ToDateTime(Console.ReadLine()!);
    System.Console.Write("Enter your Email: ");
    string email = Console.ReadLine()!;
    var user = new User()
    {
        FirstName = firstName,
        LastName = lastName,
        DateBirthd = dateBirtd,
        Email = email
    };
    userServices.CreateUser(user);
}

void UpdateUser()
{
    System.Console.Write("Enter your Id for update user: ");
    int id = Convert.ToInt32(Console.ReadLine());
    System.Console.Write("Enter your FirstName: ");
    string firstName = Console.ReadLine()!;
    System.Console.Write("Enter your LastName: ");
    string lastName = Console.ReadLine()!;
    System.Console.Write("Enter your DateBirthd: ");
    DateTime dateBirtd = Convert.ToDateTime(Console.ReadLine()!);
    System.Console.Write("Enter your Email: ");
    string email = Console.ReadLine()!;
    var user = new User()
    {
        Id = id,
        FirstName = firstName,
        LastName = lastName,
        DateBirthd = dateBirtd,
        Email = email
    };
    userServices.UpdateUser(user);
}
void DeleteUser()
{
    System.Console.Write("Enter your Id for delete user: ");
    int id = Convert.ToInt32(Console.ReadLine());
    var user = userServices.GetUser(id);
    userServices.DeleteUser(user!);
}