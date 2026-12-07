
using System;

namespace oopSession01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01

            #region Question 1

            // a) What happens when a DeliveryAddress variable
            // is copied into another variable and the copy is modified?

            // DeliveryAddress is a struct (Value Type).
            // When we copy it, a new separate copy is created.
            // Changing the copy does NOT affect the original.


            // b) What happens when a Customer variable is copied
            // into another variable and one variable modifies the object?

            // Customer is a class (Reference Type).
            // Both variables refer to the same object.
            // Changing one variable's object also affects the other.

            #endregion


            #region Question 2

            // a) Identify at least three problems with this design
            // from an encapsulation perspective.

            // 1. The fields are public, which means they can be
            // accessed and modified directly from outside the struct.

            // 2. There are no properties or methods to control
            // access to the variables.

            // 3. There is no validation associated with the variables.


            // b) How can private fields and public properties
            // improve this design?

            // Private fields protect data from direct access.
            // Public properties provide controlled access
            // through get and set methods.

            #endregion

            #endregion


            #region Part 02
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

                string trackingCode = ReadString("Tracking Code: ");

                string description = ReadString("Description: ");

                double weight = ReadWeight("Weight: ");

                decimal deliveryFee = ReadFee("Delivery Fee: ");

                string city = ReadString("City: ");

                string street = ReadString("Street: ");

                int buildingNumber = ReadInteger("Building Number: ");


                // Create DeliveryAddress
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);


                // Create Shipment
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );


                // Add Shipment to DeliveryCenter
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("\nShipment added successfully.");

                    Console.WriteLine("\n--- Shipment " + (i + 1) + " ---");

                    center[i].PrintShipment();
                }
                else
                {
                    Console.WriteLine("\nFailed to add shipment.");
                }
            }


            //Print the three shipments using Integer Indexer
            Console.WriteLine("\n========== All Shipments ==========");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("\n--- Shipment " + (i + 1) + " ---");

                Shipment shipment = center[i];

                shipment.PrintShipment();
            }


            // Search for a shipment using Tracking Code
            Console.WriteLine("\n========== Search Shipment ==========");

            string searchCode = ReadString("Enter a tracking code to search: ");


            // Use String Indexer
            Shipment result = center[searchCode];


            // Check if shipment was found
            if (string.IsNullOrWhiteSpace(result.TrackingCode))
            {
                Console.WriteLine("Shipment not found.");
            }
            else
            {
                Console.WriteLine("\nShipment found!");

                result.PrintShipment();
            }


            // Demonstrate DeliveryAddress struct copy behavior
            Console.WriteLine("\n========== Struct Copy Test ==========");

            DeliveryAddress originalAddress =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";

            copiedAddress.BuildingNumber = 20;

            // Print both addresses
            Console.WriteLine("Original Address: " +
                originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copiedAddress.GetFullAddress());


            Console.WriteLine("\nProgram Finished Successfully.");

            #endregion
        }


        #region Input Methods

        static string ReadString(string message)
        {
            string value;

            while (true)
            {
                Console.Write(message);

                value = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine("Invalid input! Please try again.");
            }
        }


        // Read Weight
        static double ReadWeight(string message)
        {
            double value;

            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out value))
                {
                    if (value > 0 &&
                        !double.IsNaN(value) &&
                        !double.IsInfinity(value))
                    {
                        return value;
                    }
                }

                Console.WriteLine("Invalid Weight! Enter a number greater than 0.");
            }
        }


        // Read Delivery Fee
        static decimal ReadFee(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value))
                {
                    if (value > 0)
                    {
                        return value;
                    }
                }

                Console.WriteLine("Invalid Fee! Enter a number greater than 0.");
            }
        }


        // Read integer
        static int ReadInteger(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }

                Console.WriteLine("Invalid Building Number! Enter an integer.");
            }
        }

        #endregion
    }
}

