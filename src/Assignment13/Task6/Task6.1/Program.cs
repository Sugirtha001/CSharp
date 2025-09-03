namespace Task6
{
    /// <summary>
    /// Contains the main method, which serves as the entry point of the application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The entry point of the application.
        /// The method marks the beginning of the program execution.
        /// </summary>
        public static void Main()
        {
            List<int> list = new List<int> { 1, 2, 3, 4, 5};
            Stack<int> stack = new Stack<int>();
            Queue<int> queue = new Queue<int>();
            stack.Push(2);
            stack.Push(2);
            stack.Push(3);
            stack.Push(4);
            stack.Push(5);
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            queue.Enqueue(4);
            queue.Enqueue(5);
            Console.WriteLine($"Sum of elements in List  : {SumHandler.SumOfNumbers(list)}");
            Console.WriteLine($"Sum of elements in Stack : {SumHandler.SumOfNumbers(stack)}");
            Console.WriteLine($"Sum of elements in Queue : {SumHandler.SumOfNumbers(queue)}");
        }
    }
}