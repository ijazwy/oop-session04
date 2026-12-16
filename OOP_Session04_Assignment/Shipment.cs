using System;

namespace OOP_Session04_Assignment
{
    public abstract class Shipment
    {
        // 1. Private fields
        private string _trackingCode = string.Empty;
        private string _description = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;

        // 2. Properties

        // Read-only from outside
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        // Read/write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        // Read/write with validation
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        // Public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set { _deliveryFee = value; }
        }

        // Composition: the shipment owns this address. DeliveryAddress is a struct,
        // so the address is stored inside the shipment and cannot outlive it.
        public DeliveryAddress Destination { get; set; }

        // Each shipment type calculates its own estimated cost.
        public abstract decimal EstimatedCost { get; }

        // 3. Constructor overloading

        // Constructor 1: Default values
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, default)
        {
        }

        // Constructor 2: Custom values
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid tracking code");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid description");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero");

            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery fee must be greater than zero");

            _trackingCode = trackingCode;
            _description = description;
            _weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // 4. Update delivery fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // Updates the shipment weight.
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }

        // Updates the shipment weight after adding the extra packing weight.
        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
            {
                Weight = newWeight + packingWeight;
            }
        }

        // Delivery fee plus weight charge. Derived types add their own fees.
        protected decimal CalculateBaseCost()
        {
            return DeliveryFee + (Weight * 5);
        }

        // Each shipment type prints its own information.
        public abstract void PrintShipment();
    }
}
