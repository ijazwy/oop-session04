using System;

namespace OOP_Session04_Assignment
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        // ExtraFee must be greater than or equal to 0.
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0)
                throw new ArgumentException("Extra fee must be greater than or equal to zero");

            ExtraFee = extraFee;
        }

        // DeliveryFee + (Weight x 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost() + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Extra Fee : " + ExtraFee + " EGP");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Out for Delivery.";
        }

        // 8% of the estimated cost.
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
