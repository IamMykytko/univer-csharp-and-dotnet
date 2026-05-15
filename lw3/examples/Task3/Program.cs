// Продемонструвати основні методи класу List

namespace Task3
{
    internal class Program
    {
        static void Print(List<int> list)
        {
            Console.WriteLine($"[{string.Join("; ", list)}]");
        }

        static void Main(string[] args)
        {
            var list = new List<int>();

            Console.WriteLine("Add items to the list");
            list.Add(10);
            list.Add(5);
            list.Add(8);
            list.Add(10);
            list.Add(1);
            Print(list);

            Console.WriteLine("Delete item by index");
            list.RemoveAt(2);
            Print(list);

            Console.WriteLine("Add new items");
            list.AddRange([50, 12, 10, 27]);
            Print(list);

            Console.WriteLine("Delete by value");
            list.Remove(10);
            Print(list);

            Console.WriteLine("Sort items");
            list.Sort();
            Print(list);

            Console.WriteLine("Reverse items");
            list.Reverse();
            Print(list);

            Console.WriteLine("Insert new item");
            list.Insert(3, 1000);
            Print(list);

            Console.WriteLine("Get slice");
            var slice = list[2..5];
            Print(slice);

            Console.WriteLine("Clear list");
            list.Clear();
            Print(list);
        }
    }
}
