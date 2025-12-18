using Login_By_using_ADO_.NET.BLL;
using Login_By_using_ADO_.NET.Model;
using System;
using System.Threading.Tasks;

public class Program
{
          public static async Task Main(string[] args)
    { 
            IUserService userService = new UserService();

        while (true)
        {
           
            Console.WriteLine("1. Register User");
            Console.WriteLine("2. Login User");
            Console.WriteLine("3. Get User By Id");
            Console.WriteLine("4. Get All Users");
            Console.WriteLine("5. Update User");
            Console.WriteLine("6. Delete User");
            Console.WriteLine("7. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": 
                    Console.Write("Enter Full Name: ");
                    string fullName = Console.ReadLine();
                    Console.Write("Enter Email: ");
                    string email = Console.ReadLine();
                    Console.Write("Enter Password: ");
                    string password = Console.ReadLine();

                    User newUser = new User()
                    {
                        Full_Name = fullName,
                        Email = email,
                        Password = password
                    };

                    bool regRes = await userService.Register(newUser);
                    Console.WriteLine(regRes ? "User Registered Successfully" : "Registration Failed");
                    break;

                case "2": 
                    Console.Write("Enter Email: ");
                    string loginEmail = Console.ReadLine();
                    Console.Write("Enter Password: ");
                    string loginPassword = Console.ReadLine();

                    bool loginRes = await userService.Login(loginEmail, loginPassword);
                    Console.WriteLine(loginRes ? "Login Successful" : "Login Failed");
                    break;

                case "3": 
                    Console.Write("Enter User Id: ");
                    int id = int.Parse(Console.ReadLine());
                    User user = await userService.GetUser(id);
                    if (user != null)
                        Console.WriteLine($"Id: {user.Id}, Name: {user.Full_Name}, Email: {user.Email}");
                    else
                        Console.WriteLine("User not found");
                    break;

                case "4": 
                    List<User> users = await userService.GetAllUsers();
                    if (users.Count > 0)
                    {
                        Console.WriteLine("===== All Users =====");
                        foreach (var item in users)
                        {
                            Console.WriteLine($"Id: {item.Id}, Name: {item.Full_Name}, Email: {item.Email}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No users found");
                    }
                    break;

                case "5":
                    Console.Write("Enter User Id to Update: ");
                    int uid = int.Parse(Console.ReadLine());

                    Console.WriteLine("\nWhat do you want to update?");
                    Console.WriteLine("1. Full Name");
                    Console.WriteLine("2. Email");
                    Console.WriteLine("3. Password");
                    Console.WriteLine("You can select multiple options (e.g., 1,2 or 1,3,2)");
                    Console.Write("Enter your choices: ");

                    string choices = Console.ReadLine();  

                    User u = new User();

                    if (choices.Contains("1"))
                    {
                        Console.Write("Enter New Full Name: ");
                        u.Full_Name = Console.ReadLine();
                    }

                    if (choices.Contains("2"))
                    {
                        Console.Write("Enter New Email: ");
                        u.Email = Console.ReadLine();
                    }

                    if (choices.Contains("3"))
                    {
                        Console.Write("Enter New Password: ");
                        u.Password = Console.ReadLine();
                    }

                    bool updated = await userService.UpdateUser(uid, u);
                    Console.WriteLine(updated ? "User Updated Successfully" : "Update Failed");
                    break;

                case "6": 
                    Console.Write("Enter User Id to Delete: ");
                    int deleteId = int.Parse(Console.ReadLine());
                    bool delRes = await userService.DeleteUser(deleteId);
                    Console.WriteLine(delRes ? "User Deleted Successfully" : "Delete Failed");
                    break;

                case "7": 
                    Console.WriteLine("Exiting Program File...");
                    return;

                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
        }
    }
}


