using System;
using System.Collections.Generic;
using System.Text;

namespace oop_3
{
    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment[] shipments;
        private int count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }

       
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < count)
                {
                    shipments[index] = value;
                }
            }
        }

       
        public Shipment this[string trackingCode]
        {
            get
            {
                int i;

                for (i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (count >= 20 || shipment == null)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;

            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int i;
            int j;

            for (i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine();
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("----------------------------");

            if (count == 0)
            {
                Console.WriteLine("No Shipments Found");
            }

            int i;

            for (i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine("----------------------------");
            }
        }
    }
}
