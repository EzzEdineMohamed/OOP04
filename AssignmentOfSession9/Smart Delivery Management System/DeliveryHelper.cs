using AssignmentOfSession6.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession8.Smart_Delivery_Management_System
{
    internal static class DeliveryHelper
    {
        #region Methods
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        } 
        #endregion
    }
}
