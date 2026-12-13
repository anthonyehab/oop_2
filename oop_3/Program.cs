using System.Numerics;

namespace oop_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part_1
            #region question_1

            #region section_a
            // Class is a reference type
            // Struct is a value type
            #endregion
            #region section_b
            //Classes support inheritance
            //Classes are suitable for complex objects
            //They make code easier to reuse, extend and maintain
            #endregion


            #endregion
            #region question_2
            #region section_a
            //Shipment
            #endregion
            #region section_b
            //ExpressShipment
            #endregion
            #region section_c
            //TrackingCode
            #endregion
            #region section_d
            // makes code easier to maintain
            #endregion

            #endregion
            #endregion
            #region part_2
                Console.Write("Enter Center Name: ");
                string centerName = Console.ReadLine();

                DeliveryCenter center = new DeliveryCenter(centerName);

                Console.WriteLine("Enter Standard Shipment");

                string code1 = ReadTrackingCode();
                string desc1 = ReadDescription();
                decimal weight1 = ReadWeight();
                decimal fee1 = ReadDeliveryFee();
                DeliveryAddress address1 = ReadAddress();

                StandardShipment standard = new StandardShipment(
                    code1, desc1, weight1, fee1, address1);

                // Create Express Shipment
                Console.WriteLine("Enter Express Shipment");

                string code2 = ReadTrackingCode();
                string desc2 = ReadDescription();
                decimal weight2 = ReadWeight();
                decimal fee2 = ReadDeliveryFee();
                DeliveryAddress address2 = ReadAddress();

                Console.Write("Enter Extra Fee: ");
                decimal extraFee = decimal.Parse(Console.ReadLine());

                ExpressShipment express = new ExpressShipment(
                    code2, desc2, weight2, fee2, address2, extraFee);

                Console.WriteLine("Enter International Shipment ");

                string code3 = ReadTrackingCode();
                string desc3 = ReadDescription();
                decimal weight3 = ReadWeight();
                decimal fee3 = ReadDeliveryFee();
                DeliveryAddress address3 = ReadAddress();

                Console.Write("Enter Destination Country: ");
                string country = Console.ReadLine();

                Console.Write("Enter Customs Fee: ");
                decimal customsFee = decimal.Parse(Console.ReadLine());

                InternationalShipment international =
                    new InternationalShipment(
                        code3, desc3, weight3, fee3,
                        address3, country, customsFee);

              
                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                
                Console.WriteLine("All Shipments:");
                center.PrintAllShipments();
                Console.Write("Enter Tracking Code to Search: ");
                string searchCode = Console.ReadLine();

                Shipment found = center[searchCode];

                if (found != null)
                {
                    Console.WriteLine("Shipment Found:");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment Not Found");
                }

                // Remove Shipment
                Console.Write("Enter Tracking Code to Remove: ");
                string removeCode = Console.ReadLine();

                bool result = center.RemoveShipment(removeCode);

                if (result == true)
                {
                    Console.WriteLine("Shipment Removed Successfully");
                }
                else
                {
                    Console.WriteLine("Shipment Not Found");
                }

                // Print Remaining Shipments
                Console.WriteLine("\nRemaining Shipments:");
                center.PrintAllShipments();

                Console.ReadKey();
            }

            static string ReadTrackingCode()
            {
                Console.Write("Enter Tracking Code: ");
                return Console.ReadLine();
            }

            static string ReadDescription()
            {
                Console.Write("Enter Description: ");
                return Console.ReadLine();
            }

            static decimal ReadWeight()
            {
                Console.Write("Enter Weight: ");
                return decimal.Parse(Console.ReadLine());
            }

            static decimal ReadDeliveryFee()
            {
                Console.Write("Enter Delivery Fee: ");
                return decimal.Parse(Console.ReadLine());
            }

            static DeliveryAddress ReadAddress()
            {
                Console.Write("Enter City: ");
                string city = Console.ReadLine();

                Console.Write("Enter Street: ");
                string street = Console.ReadLine();

                Console.Write("Enter Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(
                    city, street, buildingNumber);

                return address;
            }
        }
            #endregion
    }
    