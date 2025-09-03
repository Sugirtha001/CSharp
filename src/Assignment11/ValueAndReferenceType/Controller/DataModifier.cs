using ValueAndReferenceType.Model;

namespace ValueAndReferenceType.Controller
{
    /// <summary>
    /// Contains a method to modify the data of value type and reference type.
    /// </summary>
    public static class DataModifier
    {
        /// <summary>
        /// Modifies the data of value type and reference type.
        /// </summary>
        /// <param name="number">Represents data of value type.</param>
        /// <param name="person">Represents data of reference type.</param>
        public static void ChangeTheValuesOfValueAndReferenceTypes(int number, Person person)
        {
            person.Name = "Sugirtha";
            number = number + 1;
        }
    }
}
