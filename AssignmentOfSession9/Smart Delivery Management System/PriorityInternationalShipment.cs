using AssignmentOfSession6.Smart_Delivery_Management_System;
using AssignmentOfSession7.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession8.Smart_Delivery_Management_System
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        #region Ctors
        public PriorityInternationalShipment(
       string trackingCode,
       string description,
       int weight,
       decimal deliveryFee,
       DeliveryAddress destination,
       string destinationCountry,
       decimal customsFee)
       : base(
           trackingCode,
           description,
           weight,
           deliveryFee,
           destination,
           destinationCountry,
           customsFee)
        {
        }
        #endregion

        #region Methods
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report for {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }
        #endregion
    }
}
