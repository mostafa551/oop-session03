namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //======Part 01 — Theoretical Questions=====

            //====Q1====
            // 
            //a) Overloading: many methods with the same name but different parameters.
            //   Overriding: providing a new implementation of an inherited virtual method.
            //
            //b) Static binding: Method call is determined at compile time.
            //   Dynamic Binding: Method call is determined at runtime based on the object's type.
            //
            //====Q2====
            //
            //a) to prevents other classes from inheriting from that class.
            //
            //b) sealed class: prevents inheritance.
            //   sealed method: prevents making overriding of specific method.
            //
            //c) no, can't be. because sealed keyword prevents classes from overriding the medthod.



            //======Part 02 — Practical Questions=====

            Console.Write("Enter Driver ID: ");
            int driverId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter Driver Full Name: ");
            string driverName = Console.ReadLine() ?? "";

            Console.Write("Enter Driver Phone Number: ");
            string driverPhoneNumber = Console.ReadLine() ?? "";

            Driver driver = new Driver(driverId, driverName, driverPhoneNumber);


            // 1. Create Delivery Center and assign its independently created driver

            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);
            center.Driver = driver;


            

            (string, string, decimal, decimal, DeliveryAddress)
                ReadCommonData()
            {
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine() ?? "0");

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                return (
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );
            }


            // 2. Standard Shipment

            Console.WriteLine("\n===== STANDARD SHIPMENT =====");

            var standardData = ReadCommonData();

            StandardShipment standard = new StandardShipment(
                standardData.Item1,
                standardData.Item2,
                standardData.Item3,
                standardData.Item4,
                standardData.Item5
            );


            // 3. Express Shipment

            Console.WriteLine("\n===== EXPRESS SHIPMENT =====");

            var expressData = ReadCommonData();

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");

            ExpressShipment express = new ExpressShipment(
                expressData.Item1,
                expressData.Item2,
                expressData.Item3,
                expressData.Item4,
                expressData.Item5,
                extraFee
            );


            // 4. International Shipment

            Console.WriteLine("\n===== INTERNATIONAL SHIPMENT =====");

            var internationalData = ReadCommonData();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");

            InternationalShipment international =
                new InternationalShipment(
                    internationalData.Item1,
                    internationalData.Item2,
                    internationalData.Item3,
                    internationalData.Item4,
                    internationalData.Item5,
                    country,
                    customsFee
                );

            // Demonstrate both weight-update overloads.
            standard.UpdateWeight(standard.Weight + 1m);
            express.UpdateWeight(express.Weight, 0.5m);

            // CompletedShipment is sealed and cannot be subclassed.
            CompletedShipment completed = new CompletedShipment(
                "COMP-001",
                "Completed shipment",
                1m,
                50m,
                standardData.Item5
            );

            PriorityInternationalShipment priorityInternational =
                new PriorityInternationalShipment(
                    internationalData.Item1 + "-PRIORITY",
                    internationalData.Item2,
                    internationalData.Item3,
                    internationalData.Item4,
                    internationalData.Item5,
                    country,
                    customsFee
                );


            // 5. Add Shipments

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 6. Print All Shipments

            center.PrintAllShipments();

            // Print each shipment through the helper; virtual dispatch selects its override.
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            // A Shipment array can hold objects of different derived types.
            Shipment[] mixedShipments =
            {
                standard,
                express,
                international,
                completed,
                priorityInternational
            };

            Console.WriteLine("\n===== MIXED SHIPMENT ARRAY =====");
            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
            }

            // The sealed override cannot be overridden by a further subclass.
            Console.WriteLine("\n===== PRIORITY CUSTOMS REPORT =====");
            priorityInternational.GenerateCustomsReport();


            // 7. Search Using String Indexer

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 8. Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment removed successfully!");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 9. Print Remaining Shipments

            center.PrintAllShipments();




        }
    }
}
