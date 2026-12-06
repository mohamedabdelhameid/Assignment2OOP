namespace Assignment1OOP
{
    internal struct DeliveryAddress
    {
        private string city;
        private string street;
        private int buildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{street} {buildingNumber}, {city}";
        }

        public void UpdateAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }
    }
}
