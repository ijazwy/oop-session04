using System;

namespace OOP_Session04_Assignment
{
    // No extra properties. Constructor chaining sends the values to Shipment.
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost(); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description : " + Description);
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Ready.";
        }

        // 5% of the estimated cost.
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
