using System;

namespace OOP_Session04_Assignment
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry = string.Empty;
        private decimal _customsFee;

        // DestinationCountry cannot be null, empty, or whitespace.
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        // CustomsFee must be greater than or equal to 0.
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Destination country is required");

            if (customsFee < 0)
                throw new ArgumentException("Customs fee must be greater than or equal to zero");

            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // DeliveryFee + (Weight x 5) + CustomsFee
        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost() + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }

        // 12% of the estimated cost.
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        // Virtual so a derived class can replace the report. A child may seal its override.
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee : " + CustomsFee + " EGP");
        }
    }
}
