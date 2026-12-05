namespace C50_GSatTue_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01
            // a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //answer: its remains unchanged because DeliveryAddress is a (struct),a new modified copy do not affect the original.


            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
            //answer: The original variable is affected because its a (class) type . a new modified copy affects the original object.

            #endregion
            #region Question 02
            //public struct Shipment
            //{
            //    public string Description; public double Weight; public decimal DeliveryFee;

            //}
            // a) Identify at least three problems with this design from an encapsulation perspective.
            //answer: 1- no validation, 2- user can put any values, 3- no Data Hiding.


            // b) How can private fields and public properties improve this design?
            //answer: 1- private fields can hide the data from outside access, 
            //        2- public properties and use setters and getters to control read and write access, allowing for validation using if statements.

            #endregion

            //Part 02 : Practical
            #region Question 01
            //public struct Shipment
            //DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            //DeliveryAddress copy = original;        
            //copy.Street = "Makram Ebeid Street";  
            //copy.BuildingNumber = 20;

            //Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            //Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");

            #endregion
            #region Question 02
            //Ceate a Shipment struct
            DeliveryCenter center = new DeliveryCenter();
            bool isValid;

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                double weight;
                do
                {
                    Console.Write("Weight: ");
                    isValid = double.TryParse(Console.ReadLine(), out weight) && weight > 0;
                } while (!isValid);

                decimal fee;
                do
                {
                    Console.Write("Delivery Fee: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out fee) && fee > 0;
                } while (!isValid);

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                int building;
                do
                {
                    Console.Write("Building Number: ");
                    isValid = int.TryParse(Console.ReadLine(), out building) && building > 0;
                } while (!isValid);

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");

                shipment.PrintShipment();
                Console.WriteLine();
            }

            // Struct copy test
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            
            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
            #endregion
        }
    }
}
