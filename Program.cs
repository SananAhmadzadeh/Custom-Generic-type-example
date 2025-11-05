//List classını Custom yazmaq (Generic olacaq) .
// Capacity, Count, Indexer List-in Add() Find() FindAll() Remove() RemoveAll(), Foreach() metodları da olacaq.


using GenericExample.Models;
//Yaratmış olduğumuz generic classdan int tipində obyek yaradırıq

ListGeneric<int> numbers = new ListGeneric<int>();
Console.WriteLine("*******************************");
Console.WriteLine("1.Element add edilir");
numbers.Add(1);
numbers.Add(2);
numbers.Add(3);
numbers.Add(4);
numbers.Add(5);
numbers.Add(6);
Console.WriteLine("*******************************");
Console.WriteLine("2.Element sayi: Count");
int count = numbers.Count();
Console.WriteLine(count);

Console.WriteLine("*******************************");
Console.WriteLine("3.Indexere esasen element get etmek");
Console.WriteLine(numbers[4]);

Console.WriteLine("*******************************");
Console.WriteLine("4.ForEach ile iterasiya etmek");
numbers.ForEach();

Console.WriteLine("*******************************");
Console.WriteLine("5.Remove etmek, yalniz birini");
int[] newArr1 = numbers.Remove(numbers.values, 1);
foreach (int item in newArr1)
    Console.WriteLine(item);
Console.WriteLine("*******************************");
Console.WriteLine("6.Remove etmek, daxil edilen elementin hamisini");
int[] newArr2 = numbers.RemoveAll(numbers.values, 0);
foreach (int item in newArr2)
    Console.WriteLine(item);

Console.WriteLine("*******************************");
Console.WriteLine("7.Verilen serte esasen uygun gelen ilk elementi qaytarmaq");
Console.WriteLine(numbers.Find(x => x % 2 != 0, numbers.values));

Console.WriteLine("*******************************");
Console.WriteLine("8.Verilen serte esasen uygun gelen butun elementleri qaytarmaq");
foreach (int item in numbers.FindAll(x => x % 2 != 0, numbers.values))
{
    Console.WriteLine(item);
}








