using ClasssroomBooking.Models;
using System.Collections.Generic;

namespace ClassroomBooking.Services
{
    public class UserService
    {
        public List<User> users = new List<User>
        {
            new UserService { Id = 1, Name = "Иван Петров", Login = "petrov", Role = "Преподаватель"},
            new UserService { Id = 2, Name = "Анна Смирнова", Login = "smirnova", Role = "Преподаватель"},
            new UserService { Id = 3, Name = "Администратор", Login = "admin", Role = "Администратор"}
        };
        
        public List<User> GerUsers()
        {
            return users;
        }
            
    }
}