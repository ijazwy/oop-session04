using System;

namespace OOP_Session04_Assignment
{
    public class DeliveryCenter
    {
        // Private array. The center stores up to 20 shipments.
        private Shipment?[] _shipments;

        public string CenterName { get; set; } = string.Empty;

        public DeliveryCenter()
        {
            _shipments = new Shipment?[20];
        }

        // 1. Integer indexer
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        // 2. String indexer (search by tracking code)
        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipment in _shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }

        // 3. AddShipment method
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                // Find the first empty position
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            // No available positions
            return false;
        }

        // Remove a shipment by tracking code. Returns false when it is not found.
        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? current = _shipments[i];

                if (current != null && current.TrackingCode == trackingCode)
                {
                    for (int j = i; j < _shipments.Length - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_shipments.Length - 1] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");

            if (string.IsNullOrWhiteSpace(CenterName))
            {
                Console.WriteLine("Delivery Center");
            }
            else
            {
                Console.WriteLine("Delivery Center : " + CenterName);
            }

            Console.WriteLine("==========================================");

            // One call per shipment. The runtime picks the override for the real type.
            bool first = true;

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];

                if (shipment == null)
                {
                    continue;
                }

                if (!first)
                {
                    Console.WriteLine("------------------------------------------");
                }

                shipment.PrintShipment();
                first = false;
            }
        }

        // Walks every stored shipment through ITrackable. The status text comes from the real object.
        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] is ITrackable trackable)
                {
                    DeliveryReport.PrintShipment(trackable);
                }
            }
        }

        public void PrintRemainingShipments()
        {
            PrintSection("Remaining Shipments");
        }

        private void PrintSection(string title)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine(title);
            Console.WriteLine("=====================================");
            Console.WriteLine();

            bool first = true;

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];

                if (shipment == null)
                {
                    continue;
                }

                if (!first)
                {
                    Console.WriteLine();
                    Console.WriteLine("-------------------------------------");
                    Console.WriteLine();
                }

                shipment.PrintShipment();
                first = false;
            }
        }
    }
}
