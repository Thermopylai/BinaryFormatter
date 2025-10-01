using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
namespace BinaryFormatter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            


            string fileName = "out.json";
            Person person = new Person
            {
                Name = "John Doe",
                Age = 30,
                City = new City
                {
                    Name = "New York",
                    Population = 8419600
                }
            };
            Console.WriteLine("Original 'Person' object:");
            Console.WriteLine(person);
            Serializer.SerializeToBinary(fileName, person);
            Console.WriteLine("'Person' object serialized to 'out.json' file.");
            Person deserializedPerson = Serializer.DeserializeFromBinary(fileName);
            Console.WriteLine("'out.json' file deserialized to 'Person' object.");
            Console.WriteLine("Deserialized 'Person' object:");
            Console.WriteLine(deserializedPerson);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        public class Serializer
        {
            
            // Note: BinaryFormatter is obsolete and not recommended for new development.   
            // This example is for educational purposes only.

            public static void SerializeToBinary(string fileName, Person person)
            {
                // Serialize the object to a binary file
                using (FileStream fs = new FileStream(fileName, FileMode.Create))
                {
                    //IFormatter formatter = new BinaryFormatter(); // <-- This line causes a warning
                    IFormatter formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter(); // <-- Fully qualify the type
                    formatter.Serialize(fs, person);
                }
            }
            public static Person DeserializeFromBinary(string fileName)
            {
                // Deserialize the object from a binary file
                using (FileStream fs = new FileStream(fileName, FileMode.Open))
                {
                    //IFormatter formatter = new BinaryFormatter(); // <-- This line causes a warning   
                    IFormatter formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter(); // <-- Fully qualify the type
                    return (Person)formatter.Deserialize(fs);
                }
            }
        }
    }

    // Mark the classes as [Serializable]
    [Serializable]
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public City City { get; set; }
        public override string ToString()
        {
            return $"{Name}, {Age} years old, lives in {City.Name} with a population of {City.Population}.";
        }
    }
    [Serializable]
    public class City
    {
        public string Name { get; set; }
        public int Population { get; set; } 
    }
}
