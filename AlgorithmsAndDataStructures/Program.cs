// See https://aka.ms/new-console-template for more information

using AlgorithmsAndDataStructures.HashTable;

Console.WriteLine("Hello, World!");


var d = new DictionaryDotnet<string, int>(capacity: 8);

d.TryAdd("a", 1);
d.TryAdd("b", 2);
d.TryAdd("c", 3);

Console.WriteLine(d.ContainsKey("b"));             // True
Console.WriteLine(d.TryGetValue("c", out var v));  // True, v=3
Console.WriteLine(d.TryGetValue("x", out _));      // False
Console.WriteLine(d["a"]);                         // 1