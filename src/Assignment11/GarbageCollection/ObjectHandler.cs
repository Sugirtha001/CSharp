namespace GarbageCollection
{
    /// <summary>
    /// Contains methods create and destroy large objects.
    /// </summary>
    public class ObjectHandler
    {
        /// <summary>
        /// Creates and Destroys a large memory.
        /// </summary>
        public void CreateAndDestroyObject()
        {
            List<PersonDetail> list = new List<PersonDetail>();
            Console.WriteLine("Creating new object : ");
            for (int i = 0; i < 10_000_0000; i++)
            {
                PersonDetail personDetail = new PersonDetail { Name = "Sugi" };
                list.Add(personDetail);
            }

            list.Clear();
            Console.WriteLine("Initialising GC manually ");
            GC.Collect();
            Console.WriteLine("");
            Console.WriteLine("Garbage colleted.");
        }
    }
}
