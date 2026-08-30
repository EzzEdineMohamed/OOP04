using AssignmentOfSession6.Smart_Delivery_Management_System;
using AssignmentOfSession9.Smart_Delivery_Management_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession7.Smart_Delivery_Management_System
{
    internal class StandardShipment : Shipment , ITrackable , IInsurable
    {
        #region Properties
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        } 
        #endregion

        #region Ctors
        public StandardShipment(string trackingCode,
        string description,
        int weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        #endregion

        #region Methods
        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override string ToString()
        {
            return $"Standard Shipment\n\n" +
                   $"Tracking Code : {TrackingCode}\n" +
                   $"Description   : {Description}\n" +
                   $"Estimated Cost: {EstimatedCost} EGP";
        }
        #endregion
    }
}
