namespace assigment_s_2_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //a) What is the difference between a class and a struct?
            // struct : value type , stored in stack,value copy,not support Inheritance,Cannot be null by default,compiler always guarantees defulte constructor
            // class : reference type, Object stored in Heap and reference stored in Stack,reference copy, support Inheritance,Can be null,Compiler drops default constructor if custom constructor is added


            // b) Why are classes more suitable than structs for large applications?
            //due to Heap allocation and Garbage Collection.

            #endregion

            #region Q2
            // a) Which class is the parent class?
            // Shipment
            //b) Which class is the child class?
            //ExpressShipment
            //c) What members are inherited by ExpressShipment?
            //property string trackingcode
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //To avoid repeating the code
            #endregion

            #region Q5
            DeliveryCenter center = new DeliveryCenter();

            Console.Write("Enter Delivery Center Name: ");
            center.CenterName = Console.ReadLine() ?? string.Empty;
            Console.WriteLine();

            // 1. Standard Shipment
            Console.WriteLine("--- Enter Standard Shipment Data ---");
            Console.Write("Tracking Code : ");
            string sCode = Console.ReadLine() ?? string.Empty;
            Console.Write("Description : ");
            string sDesc = Console.ReadLine() ?? string.Empty;
            Console.Write("Weight : ");
            decimal sWeight = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Delivery Fee : ");
            decimal sFee = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("City : ");
            string sCity = Console.ReadLine() ?? string.Empty;
            Console.Write("Street : ");
            string sStreet = Console.ReadLine() ?? string.Empty;
            Console.Write("Building Number : ");
            int sBuilding = int.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress sAddress = new DeliveryAddress(sCity, sStreet, sBuilding);
            StandardShipment standard = new StandardShipment(sCode, sDesc, sWeight, sFee, sAddress);
            if (center.AddShipment(standard))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            Console.WriteLine();

            // 2. Express Shipment
            Console.WriteLine("--- Enter Express Shipment Data ---");
            Console.Write("Tracking Code : ");
            string eCode = Console.ReadLine() ?? string.Empty;
            Console.Write("Description : ");
            string eDesc = Console.ReadLine() ?? string.Empty;
            Console.Write("Weight : ");
            decimal eWeight = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Delivery Fee : ");
            decimal eFee = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("City : ");
            string eCity = Console.ReadLine() ?? string.Empty;
            Console.Write("Street : ");
            string eStreet = Console.ReadLine() ?? string.Empty;
            Console.Write("Building Number : ");
            int eBuilding = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Extra Fee : ");
            decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress eAddress = new DeliveryAddress(eCity, eStreet, eBuilding);
            ExpressShipment express = new ExpressShipment(eCode, eDesc, eWeight, eFee, eAddress, extraFee);
            if (center.AddShipment(express))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            Console.WriteLine();

            // 3. International Shipment
            Console.WriteLine("--- Enter International Shipment Data ---");
            Console.Write("Tracking Code : ");
            string iCode = Console.ReadLine() ?? string.Empty;
            Console.Write("Description : ");
            string iDesc = Console.ReadLine() ?? string.Empty;
            Console.Write("Weight : ");
            decimal iWeight = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Delivery Fee : ");
            decimal iFee = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("City : ");
            string iCity = Console.ReadLine() ?? string.Empty;
            Console.Write("Street : ");
            string iStreet = Console.ReadLine() ?? string.Empty;
            Console.Write("Building Number : ");
            int iBuilding = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Destination Country : ");
            string country = Console.ReadLine() ?? string.Empty;
            Console.Write("Customs Fee : ");
            decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress iAddress = new DeliveryAddress(iCity, iStreet, iBuilding);
            InternationalShipment international = new InternationalShipment(iCode, iDesc, iWeight, iFee, iAddress, customsFee, country);
            if (center.AddShipment(international))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            Console.WriteLine();

            // Print all shipments
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("==========================================");
            center.PrintAllShipments();
            Console.WriteLine();

            // Search by tracking code
            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? string.Empty;
            Shipment found = center[searchCode];
            if (found != null)
            {
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();

            // Remove by tracking code
            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? string.Empty;
            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
            Console.WriteLine();

            // Print remaining shipments
            Console.WriteLine("==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            center.PrintAllShipments();
            #endregion
        }
    }
}
