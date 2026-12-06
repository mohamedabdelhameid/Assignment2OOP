using Assignment1OOP;

namespace Assignment2OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 1

            // Q1 - A
            // Class             vs       struct
            // reference type     |       value type
            // stored in heap     |       stored in stack
            // can be inherited   |       cannot be inherited
            // nullable           |       non-nullable
            // coplex data types  |       simple data types


            // Q1 - B => suitable for complex data and we can use all features of OOP in class.


            // Q2 - A => Shipment class is a parent
            // Q2 - B => ExpressShipment class is a child
            // Q2 - C => inherit TrackingCode properties from Shipment class (Parent)
            // Q2 - D => no need to repeat code in another class and make it more organized and reusable


            // Part 2


            /*
             

                    1. Create a DeliveryCenter.
                    2. Read the center name from the user.
                    3. Create one StandardShipment.
                    4. Create one ExpressShipment.
                    5. Create one InternationalShipment.
                    6. Read all shipment data from the user.
                    7. Add the shipments to the delivery center.
                    8. Print all shipments.
                    9. Search for a shipment using the existing tracking code indexer.
                    10. Remove one shipment using its tracking code.
                    11. Print the remaining shipments.
             
             */

            DeliveryCenter dc = new DeliveryCenter();

            Console.WriteLine("Enter the name of the delivery center:");
            dc.CenterName = Console.ReadLine()!;

            Shipment s1 = new Shipment("SH001", "Laptop", 3, 80);
            StandardShipment standardShipment = new StandardShipment(s1);

            Shipment s2 = new Shipment("SH002", "Mobile Phone", 2, 60);
            ExpressShipment expressShipment = new ExpressShipment(s2, 30);

            Shipment s3 = new Shipment("SH003", "Television", 8, 120);
            InternationalShipment internationalShipment = new InternationalShipment(s3, "Germany", 100);

            dc.AddShipment(standardShipment);
            dc.AddShipment(expressShipment);
            dc.AddShipment(internationalShipment);

            Console.WriteLine("============================================");
            Console.WriteLine($"Delivery Center: {dc.CenterName}");
            Console.WriteLine("============================================");

            Console.WriteLine("All Shipments:");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nShipment {i + 1}:");
                dc[i].PrintShipment();
            }

            Console.WriteLine("============================================");
            Console.WriteLine("Write the tracking code of the shipment to remove:");
            string trackingCode = Console.ReadLine()!;

            dc.RemoveShipment(dc[trackingCode], trackingCode);

            Console.WriteLine("============================================");
            Console.WriteLine("Remaining Shipments:");
            Console.WriteLine("============================================");

            for (int i = 0; i < 3; i++)
            {
                if (dc[i] != null)
                {
                    Console.WriteLine($"\nShipment {i + 1}:");
                    dc[i].PrintShipment();
                }
            }


        }
    }
}
