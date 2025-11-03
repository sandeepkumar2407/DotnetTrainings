using System.Runtime.Serialization.Json;
using System.Xml.Serialization;

namespace SerDemo
{

    /*
    public class AddressDetails
    {
        public int Housello { get; set; }
        public string StreetName { get; set; }
        public string City { get; set; }
        private string Paddress { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            AddressDetails addressDetails = new AddressDetails();
            
            addressDetails.Housello = 4;
            addressDetails.StreetName = "Gandhi Nagar";
            addressDetails.City = "Delhi";
            XmlSerializer serializer = new XmlSerializer(typeof(AddressDetails));
            using (TextWriter writer = new StreamWriter(@"C:\Users\Admin\Desktop\Demos\ser.xml"))
            {
                serializer.Serialize(writer, addressDetails);
            }
            
            XmlSerializer serializer = new XmlSerializer(typeof(AddressDetails));
            using(TextReader read = new StreamReader(@"C:\Users\Admin\Desktop\Demos\ser.xml"))
            {
                addressDetails = (AddressDetails)serializer.Deserialize(read);
            }
            Console.WriteLine($"Houseno: {addressDetails.Housello}\n StreetName: {addressDetails.StreetName}\n City:{addressDetails.City}");
        }
    }
    */
    public class Employee
    {
        [NonSerialized]
        int Eid;
        public string EName {  get; set; }
        public string Department { get; set; }

    }
    class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.EName = "Sandeep";
            emp.Department = "Tax";
            //Console.WriteLine(emp.GetType());
            //Console.WriteLine(typeof(Employee));

            //DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(Employee));
            //FileStream buffer = File.Create(@"C:\Users\Admin\Desktop\Demos\emp.json");
            //jsonSerializer.WriteObject(buffer, emp);
            //buffer.Close();

            DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(Employee));
            FileStream buffer = File.OpenRead(@"C:\Users\Admin\Desktop\Demos\emp.json");
            Employee Demp = jsonSerializer.ReadObject(buffer) as Employee;
            buffer.Close();



        }
    }
}
