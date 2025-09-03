namespace Task6
{
    /// <summary>
    /// Contains method to sum the numbers in Stack, list or queue.
    /// </summary>
    public static class SumHandler
    {
        /// <summary>
        /// Add the numbers stored in the collection.
        /// Collection- Stack, queue, list.
        /// </summary>
        /// <param name="numbers">Represents the name of collection - list, queue, stack. </param>
        /// <returns>The sum of elements of the collection.</returns>
        public static int SumOfNumbers(IEnumerable<int> numbers)
        {
            int sum = 0;
            foreach (var number in numbers)
            {
                sum += number;
            }

            return sum;
        }
    }
}
