using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession6.Smart_Delivery_Management_System
{
    internal abstract class Shipment
    {

        #region fields
        private string? trackingcode;
        private string? description;
        private int weight;
        private decimal deliveryfee;
        private DeliveryAddress destination;
        #endregion

        #region Properties
        public string TrackingCode
        {
            get { return trackingcode; }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingcode = value;
                }
            }
        }

        public string? Description
        {
            get { return description; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public int Weight
        {
            get { return weight; }
            set {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryfee; }
            private set {
                if (value > 0)
                {
                    deliveryfee = value;
                }
            }
        }

        public DeliveryAddress Destination {
            get { return destination; }
            set { destination = value; }
        }



        public abstract decimal EstimatedCost { get;}
        
        #endregion

        #region Ctors
        // first constructor
        public Shipment( string _trackingcode )
        {
            TrackingCode = _trackingcode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown" , "Unknown" , 0);
        }

        // second constructor

        public Shipment(string _trackingcode , string _description, int _weight,decimal _deliveryFee, DeliveryAddress _destination)
        {
            TrackingCode = _trackingcode;
            Description = _description;
            Weight = _weight;
            DeliveryFee = _deliveryFee;
            Destination = _destination;
        }


        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee) {
            if (newFee > 0)
            {
                deliveryfee = newFee;
            }
        }

        public abstract void PrintShipment();
   
        #region Method overLoading Here
        public void UpdateWeight(int newWeight)
        {
            if (newWeight > Weight)
            {
                Weight = newWeight;
            }
        }

        public void UpdateWeight(int newWeight, int extraPackingWeight)
        {
            if (newWeight > Weight && extraPackingWeight >= 0)
            {
                Weight = newWeight + extraPackingWeight;
            }
        } 
        #endregion
        #endregion


    }


}
