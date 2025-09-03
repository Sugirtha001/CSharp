namespace Queue
{
    /// <summary>
    /// Contains methods to add, remove persons name to the queue <see cref="_personNames"/>.
    /// </summary>
    /// <typeparam name="T">The type representing a person's name, typically <c>string</c>.</typeparam>
    public static class QueueOperator<T>
    {
        private static Queue<T> _personNames = new Queue<T>();

        /// <summary>
        /// Adds the person's name to the queue <see cref="_personNames"/>
        /// </summary>
        /// <typeparam name="T">The type representing the name, typically <c>string</c>.</typeparam>
        /// <param name="name">Represents the name of the person.</param>
        public static void AddElementInQueue(T name)
        {
            _personNames.Enqueue(name);
        }

        /// <summary>
        /// Displays all the person's name by removing the name from the queue <see cref="_personNames"/>.
        /// </summary>
        public static void DisplayNames()
        {
            Console.WriteLine("\nNames : ");
            Console.WriteLine("=======");
            while (_personNames.Count > 0)
            {
                Console.WriteLine($"    {_personNames.Dequeue()}");
            }
        }
    }
}