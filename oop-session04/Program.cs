namespace oop_session04
{
    internal class Program
    {
        static bool isParsed;
        static void ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination)
        {

            Console.Write("TrackingCode: ");
            trackingCode = Console.ReadLine();
            Console.Write("Description: ");
            description = Console.ReadLine();
            do
            {
                Console.Write("Weight:");
                isParsed = decimal.TryParse(Console.ReadLine(), out weight);
            } while (!isParsed);
            do
            {
                Console.Write("DeliveryFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out deliveryFee);
            } while (!isParsed);
            Console.Write("City:");
            string? city = Console.ReadLine();

            Console.Write("Street: ");
            string? street = Console.ReadLine();

            int buildingNumber;
            do
            {
                Console.Write("Building Number: ");
                isParsed = int.TryParse(Console.ReadLine(), out buildingNumber);
            } while (!isParsed);

            destination = new DeliveryAddress(city!, street!, buildingNumber);

        }
        static StandardShipment CreateStandardShipment()
        {
            Console.WriteLine("=== Enter Standard Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }
        static ExpressShipment CreateExpressShipment()
        {
            Console.WriteLine("\n=== Enter Express Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            decimal extraFee;

            do
            {
                Console.Write("Enter ExtraFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out extraFee);
            } while (!isParsed);
            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
        }
        static InternationalShipment CreateInternationalShipment()
        {
            Console.WriteLine("\n=== Enter International Shipment Data ===");
            ReadBaseData(out string trackingCode, out string description, out decimal weight, out decimal deliveryFee, out DeliveryAddress destination);
            string destinationCountry;
            decimal customsFee;
            Console.Write("Enter the DestinationCountry: ");
            destinationCountry = Console.ReadLine()!;
            do
            {
                Console.Write("Enter CustomsFee:");
                isParsed = decimal.TryParse(Console.ReadLine(), out customsFee);
            } while (!isParsed);
            return new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee);
        }
        static void Main(string[] args)
        {
            #region Q01
            // Abstraction :
            // a) What is Abstraction in Object-Oriented Programming?
            // Abstraction is the process of hiding the implementation detalis and showing only the essential features to the outside world.

            // b) Why is abstraction considered one of the four pillars of OOP?
            // because it hides the implementation details and shows only the essential features to the
            // outside world (through abstract classes or interfaces)
            // This allows different parts of the system to depend on a general contract
            // instead of specific implementation details which reduces coupling between
            // classes and makes the system more flexible and easier to maintain
            // Without abstraction every class would need to know the internal details
            // of every other class it interacts with making the whole system harder
            // to extend or change.
            #endregion

            #region Q02
            // Abstract Classes vs. Interfaces

            // a) What is the difference between an Abstract Class and an Interface?
            // Abstract Class ==> provides a blue print with abstract and non-abstract members ==> we must have inheritance relaltionship.
            // Abstract Class is like a container for common code.
            // Abstract Class ==> we cannot create an object from it 
            // The Abstract Class represents a relationship between two classes (ex: Rectangle is a Shape).
            // We cannot inherit from more than one abstract class.

            // Interface ==> provides  a contract with only method signature
            // Interface represents a behavior ==> and whoever applies the interface must implement that behavior
            // we can implement more than one interface 

            // b) When would you choose an Interface instead of an Abstract Class?
            // if I want to have a code contarct or to unify the signature and have everything adhere to it
            // or if i need the class to implement more than one behavoir.

            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            // No, a class cannot inherit from multiple abstract classes -- Yes, it can implement multiple interfaces.

            #endregion

            #region The creation of the three types of shipments
            StandardShipment standardShipment = CreateStandardShipment();
            ExpressShipment expressShipment = CreateExpressShipment();
            InternationalShipment internationalShipment = CreateInternationalShipment();
            #endregion

            #region Create a DeliveryCenter
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.WriteLine("Enter Delivery Center Name: ");
            deliveryCenter.CenterName = Console.ReadLine()!;
            #endregion

            #region Add all shipments to the DeliveryCenter
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);
            #endregion

            #region Print all shipment details
            deliveryCenter.PrintAllShipments();
            #endregion

            #region Print the tracking status of every shipment.
            deliveryCenter.PrintTrackingStatuses();
            #endregion

            #region Print the insurance cost of every shipment
            deliveryCenter.PrintInsuranceCosts();
            #endregion

            #region Store the shipment objects in an ITrackable[] array and print their tracking statuses.
            ITrackable[] trackables =
               {
                standardShipment,
                expressShipment,
                internationalShipment
            };
            foreach (ITrackable trackable in trackables)
            {
                Console.WriteLine(trackable.GetTrackingStatus());
            }
            #endregion

            #region Store the shipment objects in an IInsurable[] array and print their insurance values.

            IInsurable[] insurables =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };
            foreach (IInsurable insurable in insurables)
            {
                Console.WriteLine(insurable.CalculateInsurance());
            }

            #endregion
            Console.Clear();
            Console.WriteLine("\x1b[3J");

            #region Expected Output

            Console.WriteLine("====================================");
            Console.WriteLine($"Delivery Center: {deliveryCenter.CenterName}");
            Console.WriteLine("====================================");
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("\nTracking Status\n");
            deliveryCenter.PrintTrackingStatuses();
            Console.WriteLine("\n====================================\n");
            Console.WriteLine("\nInsurance\n");
            deliveryCenter.PrintInsuranceCosts();
            Console.WriteLine("\n====================================\n");
            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");




            #endregion

        }
    }
}
