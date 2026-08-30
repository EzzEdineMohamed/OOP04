using AssignmentOfSession6.Smart_Delivery_Management_System;
using AssignmentOfSession7.Smart_Delivery_Management_System;
using AssignmentOfSession9.Smart_Delivery_Management_System.Interfaces;

namespace AssignmentOfSession9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Q1 
            // A) Abstraction in object oriented programming is hiding implementation details and show only the essential features what the object present
            // B) because it hides complex internal code details and shows only the essential features
            #endregion

            #region Q2 
            // A) difference between abstract class and interface 
            // class --> used when related classes shared share common behavior is can contain fields constractors different access modifiers and abstract members
            // interface --> is conrtact that defines what be must provided in class and implement multiple interfaces , interface can't hold field and constructors , and can hold constant values and abstract or static methods 
            // B ) When would you choose an Interface instead of an Abstract Class?
            // I would choose an Interface when different classes need to follow the same contract but do not share common state or implementation. Interfaces also allow a class to implement multiple contracts. I would choose an Abstract Class when related classes share common fields, state, or behavior that can be reused.
            // C ) no can not class inherit from abstract class but can implement mulitple intrfaces
            #endregion


            #endregion

            #region Enhanced Shipment system trying
            DeliveryAddress deliveryAddress1 =new DeliveryAddress("Cairo", "Nahas", 20);

            StandardShipment standardShipment = new StandardShipment("Sh-101", "Laptop", 20, 30, deliveryAddress1);

            DeliveryAddress deliveryAddress2 = new DeliveryAddress("Giza", "El Tahrir", 30);
                
            ExpressShipment expressShipment = new ExpressShipment("Sh-102", "TV", 50, 70, deliveryAddress2);

            DeliveryAddress deliveryAddress3 = new DeliveryAddress("Giza", "Mesaddak", 30);

            InternationalShipment internationalShipment = new InternationalShipment("Sh-103", "Clothes", 60, 100, deliveryAddress3);

            DeliveryCenter deliveryCenter = new DeliveryCenter();


            // Add all shipments to the DeliveryCenter

            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);


            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine(standardShipment);
            Console.WriteLine();

            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            Console.WriteLine(expressShipment);
            Console.WriteLine();

            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            Console.WriteLine(internationalShipment);

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine();


            // ==========================================
            // Tracking Status
            // ==========================================

            Console.WriteLine("Tracking Status");
            Console.WriteLine();

            ITrackable[] trackableShipments = {standardShipment,expressShipment,internationalShipment};


            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
                Console.WriteLine();
            }

            Console.WriteLine("==========================================");
            Console.WriteLine();


            // ==========================================
            // Insurance
            // ==========================================

            Console.WriteLine("Insurance");
            Console.WriteLine();

            IInsurable[] insurableShipments = {standardShipment,expressShipment,internationalShipment};

            Console.WriteLine($"Standard Shipment Insurance : {standardShipment.CalculateInsurance():0.00} EGP");

            Console.WriteLine($"Express Shipment Insurance : {expressShipment.CalculateInsurance():0.00} EGP");

            Console.WriteLine($"International Shipment Insurance : {internationalShipment.CalculateInsurance():0.00} EGP");
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");


            #endregion
        }
    }
}
