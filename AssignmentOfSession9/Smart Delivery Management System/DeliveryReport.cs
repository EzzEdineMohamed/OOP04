using AssignmentOfSession9.Smart_Delivery_Management_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession9.Smart_Delivery_Management_System
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()} EGP");
        }
    }
}
