// See https://aka.ms/new-console-template for more information
using Entities;
using Microsoft.AspNetCore.Identity;

Console.WriteLine("Hello, World!");


var hasher = new PasswordHasher<UserEntity>();
Console.WriteLine("Admin: " + hasher.HashPassword(new UserEntity(), "Pw1234$"));
Console.WriteLine("User: " + hasher.HashPassword(new UserEntity(), "Pw9874*"));
