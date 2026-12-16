using System;

namespace OOP_Session04_Assignment
{
public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        // Constructor
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        // Return the complete address
        public string GetFullAddress()
        {
            return $"{BuildingNumber}, {Street}, {City}";
        }
    }
}