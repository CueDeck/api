// See https://aka.ms/new-console-template for more information
using StubbedContextLib;

using var context = new StubbedContext();
context.Database.EnsureCreated();

Console.WriteLine("Database ready!");


context.DeleteSequence(3);

context.GetAllSequences();