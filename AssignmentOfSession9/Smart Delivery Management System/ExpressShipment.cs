using AssignmentOfSession6.Smart_Delivery_Management_System;
using AssignmentOfSession9.Smart_Delivery_Management_System.Interfaces;
using System;

namespace AssignmentOfSession7.Smart_Delivery_Management_System
{
    internal class ExpressShipment : Shipment , ITrackable , IInsurable
    {
        private decimal extrafee;

        #region Properties

        public decimal ExtraFee
        {
            get { return extrafee; }

            set
            {
                if (value >= 0)
                {
                    extrafee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        #endregion


        #region Ctors

        public ExpressShipment(
            string trackingCode,
            string description,
            int weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            ExtraFee = extraFee;
        }

        public ExpressShipment(string _trackingcode, string _description, int _weight, decimal _deliveryFee, DeliveryAddress _destination) : base(_trackingcode, _description, _weight, _deliveryFee, _destination)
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
            Console.WriteLine($"ExtraFee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public override string ToString()
        {
            return $"Express Shipment Shipment\n\n" +
                   $"Tracking Code : {TrackingCode}\n" +
                   $"Description   : {Description}\n" +
                   $"Estimated Cost: {EstimatedCost} EGP";
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode}  has been Delivered";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        #endregion
    }
}