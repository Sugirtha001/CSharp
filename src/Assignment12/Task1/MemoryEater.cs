namespace Task1
{
    /// <summary>
    /// Creates and add memory to the list.
    /// </summary>
    public class MemoryEater
    {
        /// <summary>
        /// Creates memory and after a certain count of object created the list is cleared.
        /// </summary>
        public void Allocate()
        {
            List<int[]> memAlloc = new List<int[]>();
            try
            {
                for (int i = 0; i < 1000; i++)
                {
                    memAlloc.Add(new int[1000]);
                    // Thread.Sleep(1000);
                }
            }
            finally
            {
                memAlloc.Clear();
            }
        }
    }
}
