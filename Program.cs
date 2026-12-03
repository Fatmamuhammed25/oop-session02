using System;

namespace SmartDelivery
{
    struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
    }

    class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "No Description";
            Weight = 1;
            DeliveryFee = 50;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("Tracking Code  : " + TrackingCode);
            Console.WriteLine("Description    : " + Description);
            Console.WriteLine("Weight         : " + Weight + " KG");
            Console.WriteLine("Delivery Fee   : " + DeliveryFee + " EGP");
            Console.WriteLine("Destination    : " + Destination.City + ", " + Destination.Street + ", " + Destination.BuildingNumber);
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }
    }

    class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            base.PrintShipment();
        }
    }

    class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine("Extra Fee      : " + ExtraFee + " EGP");
        }
    }

    class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine("Country        : " + DestinationCountry);
            Console.WriteLine("Customs Fee    : " + CustomsFee + " EGP");
        }
    }

    class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Delivery Center Name:");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine();
            Console.WriteLine("Enter Standard Shipment Data");
            Console.Write("Tracking Code: ");
            string code1 = Console.ReadLine();
            Console.Write("Description: ");
            string description1 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal fee1 = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city1 = Console.ReadLine();
            Console.Write("Street: ");
            string street1 = Console.ReadLine();
            Console.Write("Building Number: ");
            int building1 = int.Parse(Console.ReadLine());
            DeliveryAddress address1 = new DeliveryAddress(city1, street1, building1);
            StandardShipment standard = new StandardShipment(code1, description1, weight1, fee1, address1);

            Console.WriteLine();
            Console.WriteLine("Enter Express Shipment Data");
            Console.Write("Tracking Code: ");
            string code2 = Console.ReadLine();
            Console.Write("Description: ");
            string description2 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city2 = Console.ReadLine();
            Console.Write("Street: ");
            string street2 = Console.ReadLine();
            Console.Write("Building Number: ");
            int building2 = int.Parse(Console.ReadLine());
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());
            DeliveryAddress address2 = new DeliveryAddress(city2, street2, building2);
            ExpressShipment express = new ExpressShipment(code2, description2, weight2, fee2, address2, extraFee);

            Console.WriteLine();
            Console.WriteLine("Enter International Shipment Data");
            Console.Write("Tracking Code: ");
            string code3 = Console.ReadLine();
            Console.Write("Description: ");
            string description3 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city3 = Console.ReadLine();
            Console.Write("Street: ");
            string street3 = Console.ReadLine();
            Console.Write("Building Number: ");
            int building3 = int.Parse(Console.ReadLine());
            Console.Write("Destination Country: ");
            string country = Console.ReadLine();
            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());
            DeliveryAddress address3 = new DeliveryAddress(city3, street3, building3);
            InternationalShipment international = new InternationalShipment(code3, description3, weight3, fee3, address3, country, customsFee);

            Console.WriteLine();
            if (center.AddShipment(standard))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            if (center.AddShipment(express))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            if (center.AddShipment(international))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center : " + center.CenterName);
            Console.WriteLine("==========================================");
            center.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("Enter Tracking Code to Search:");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];
            if (found != null)
            {
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine();
            Console.WriteLine("Enter Tracking Code to Remove:");
            string removeCode = Console.ReadLine();
            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            center.PrintAllShipments();
        }
    }
}