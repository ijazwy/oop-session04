using System;

namespace OOP_Session04_Assignment
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string label = "Shipment Insurance";

            if (shipment is StandardShipment)
            {
                label = "Standard Shipment Insurance";
            }
            else if (shipment is ExpressShipment)
            {
                label = "Express Shipment Insurance";
            }
            else if (shipment is InternationalShipment)
            {
                label = "International Shipment Insurance";
            }

            string cost = $"{shipment.CalculateInsurance():F2}";
            Console.WriteLine(label + " : " + cost + " EGP");
        }
    }
}
