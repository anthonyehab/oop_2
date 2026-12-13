using System;
using System.Collections.Generic;
using System.Text;

namespace oop_3
{
    public class Shipment

    {

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (TrackingCode!=null)
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (Description!=null)
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        // First Constructor
        public Shipment(string code)
        {
            if (code == null)
            {
                Console.WriteLine("Invalid Tracking Code"); 
            }

            trackingCode = code;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination = new DeliveryAddress("", "", 0);
        }

        // Second Constructor
        public Shipment(
            string code,
            string desc,
            decimal shipmentWeight,
            decimal fee,
            DeliveryAddress address)
        {
            if (code == null)
            {
                Console.WriteLine("Invalid Tracking Code");
                return;
            }

            if (desc == null)
            {
                Console.WriteLine("Invalid Description");
                return;
            }

            if (shipmentWeight <= 0)
            {
                Console.WriteLine("Invalid Weight");
                return;
            }

            if (fee <= 0)
            {
                Console.WriteLine("Invalid Delivery Fee");
                return;
            }

            trackingCode = code;
            description = desc;
            weight = shipmentWeight;
            deliveryFee = fee;
            Destination = address;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}" );
        }
    }
}
