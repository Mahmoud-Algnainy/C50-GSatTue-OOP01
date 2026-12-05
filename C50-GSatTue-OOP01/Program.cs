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
            DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            Shipment s = new Shipment("SH-101", "Laptop", 3, 100, address);

            s.Weight = -5;              
            s.UpdateDeliveryFee(-10);   
            s.PrintShipment();          
            #endregion
        }
    }
}
