using System;
using System.Reflection;
using Avalonia.Input;

// Inspect DragEventArgs type
var type = typeof(DragEventArgs);
Console.WriteLine($"Type: {type.FullName}");
Console.WriteLine($"Assembly: {type.Assembly.GetName().Name}");
Console.WriteLine("\nPublic Properties:");
foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
{
    Console.WriteLine($"  {prop.Name}: {prop.PropertyType.Name}");
}
Console.WriteLine("\nPublic Methods:");
foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
{
    Console.WriteLine($"  {method.Name}({string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"))})");
}