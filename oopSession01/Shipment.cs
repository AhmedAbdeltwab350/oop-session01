
using System;

namespace oopSession01
{
    public struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;


        public string TrackingCode
        {
            get
            {
                return trackingCode ?? "";
            }
        }


        public string Description
        {
            get
            {
                return description ?? "";
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public double Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0 &&
                    !double.IsNaN(value) &&
                    !double.IsInfinity(value))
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

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }


        // First Constructor
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking Code cannot be empty.");
            }

            this.trackingCode = trackingCode.Trim();

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }


        // Second Constructor
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking Code cannot be empty.");
            }

            this.trackingCode = trackingCode.Trim();


            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;

            Destination = destination;

            Description = description;

            Weight = weight;

            DeliveryFee = deliveryFee;
        }


        // DeliveryFee Method
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }


        // PrintShipment Method
        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);

            Console.WriteLine("Description: " + Description);

            Console.WriteLine("Weight: " + Weight + " KG");

            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");

            Console.WriteLine("Destination: " +
                Destination.GetFullAddress());

            Console.WriteLine("Estimated Cost: " +
                EstimatedCost + " EGP");
        }
    }
}
