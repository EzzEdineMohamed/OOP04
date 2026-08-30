using AssignmentOfSession6.Smart_Delivery_Management_System;
using AssignmentOfSession9.Smart_Delivery_Management_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession7.Smart_Delivery_Management_System
{
    internal class InternationalShipment : Shipment , ITrackable , IInsurable
    {
        private string? destinationCountry;
        private decimal customsFee;


        #region Properties
        public string? DestinationCountry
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
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        #endregion

        #region Ctors
        public InternationalShipment(string trackingCode,string description,int weight,decimal deliveryFee, DeliveryAddress destination,string destinationCountry,decimal customsFee): base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public InternationalShipment(string _trackingcode, string _description, int _weight, decimal _deliveryFee, DeliveryAddress _destination) : base(_trackingcode, _description, _weight, _deliveryFee, _destination)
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
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        public override string ToString()
        {
            return $"international shipment Shipment\n\n" +
                   $"Tracking Code : {TrackingCode}\n" +
                   $"Description   : {Description}\n" +
                   $"Estimated Cost: {EstimatedCost} EGP";
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.012m;
        }

        #endregion

    }


}
