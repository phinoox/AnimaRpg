using System;
using System.Reflection;
using Avalonia.Input;

var type = typeof(IDataTransfer);
Console.WriteLine($"IDataTransfer Methods:");
foreach (var method in type.GetMethods())
{
    Console.WriteLine($"  {method.Name}");
}
