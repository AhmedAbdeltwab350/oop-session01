
namespace oopSession01
{
    public struct DeliveryAddress
    {
        public string City { get; set; }

        public string Street { get; set; }

        public int BuildingNumber { get; set; }


        // Constructor
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }


        // GetFullAddress Method
        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }
}
