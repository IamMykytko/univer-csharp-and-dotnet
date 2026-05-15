// Продемонструвати різницю між стеком та чергою

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var stack = new Stack<int>();
            
            Console.WriteLine("Add items to the stack");
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            stack.Push(40);
            Console.WriteLine(string.Join(" ", stack));

            Console.WriteLine("Pop item from top of the stack");
            stack.Pop();
            Console.WriteLine(string.Join(" ", stack));

            var queue = new Queue<string>();

            Console.WriteLine("Add items to the queue");
            queue.Enqueue("Wake up");
            queue.Enqueue("Wash up");
            queue.Enqueue("Make coffee");
            queue.Enqueue("Prepare breakfast");
            Console.WriteLine(string.Join(" | ", queue));

            Console.WriteLine("Delete item from the queue");
            queue.Dequeue();
            Console.WriteLine(string.Join(" | ", queue));

            Console.WriteLine("Delete item from the queue");
            queue.Dequeue();
            Console.WriteLine(string.Join(" | ", queue));
        }
    }
}
