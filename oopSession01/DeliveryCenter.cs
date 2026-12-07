
using System;

namespace oopSession01
{
    public struct DeliveryCenter
    {
        private Shipment[] shipments;


        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (shipments != null && index >= 0 && index < 10)
                {
                    return shipments[index];
                }

                return default(Shipment);
            }

            set
            {
                if (shipments != null && index >= 0 && index < 10)
                {
                    shipments[index] = value;
                }
            }
        }


        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                if (shipments != null &&
                    !string.IsNullOrWhiteSpace(trackingCode))
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (string.Equals(
                            shipments[i].TrackingCode,
                            trackingCode.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                        {
                            return shipments[i];
                        }
                    }
                }

                return default(Shipment);
            }
        }


        // AddShipment Method
        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
            {
                shipments = new Shipment[10];
            }


            // Check if shipment is valid
            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
            {
                return false;
            }


            // Find the first available position
            for (int i = 0; i < 10; i++)
            {
                if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;

                    return true;
                }
            }

            return false;
        }
    }
}
