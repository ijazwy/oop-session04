using System;

namespace OOP_Session04_Assignment
{
    internal class Program
    {
        // Theoretical part is solved in Theortical_Part.docx
        static void Main(string[] args)
        {
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            // a. Create one StandardShipment.
            StandardShipment standardShipment = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                new DeliveryAddress("Cairo", "Nasr City", 10));

            // b. Create one ExpressShipment.
            ExpressShipment expressShipment = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                new DeliveryAddress("Giza", "Dokki", 20),
                30);

            // c. Create one InternationalShipment.
            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                new DeliveryAddress("Alexandria", "Stanley", 30),
                "Germany",
                100);

            // d. Add all shipments to the delivery center.
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            // e. Print all shipment details.
            deliveryCenter.PrintAllShipments();

            // f. Print the tracking status of every shipment stored in the center.
            // h. The same objects, referenced only as ITrackable.
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");

            ITrackable[] trackableShipments = new ITrackable[]
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            for (int i = 0; i < trackableShipments.Length; i++)
            {
                DeliveryReport.PrintShipment(trackableShipments[i]);
            }

            // g, i. Store the objects as IInsurable and print each insurance cost.
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");

            IInsurable[] insurableShipments = new IInsurable[]
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            for (int i = 0; i < insurableShipments.Length; i++)
            {
                DeliveryReport.PrintInsurance(insurableShipments[i]);
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}
