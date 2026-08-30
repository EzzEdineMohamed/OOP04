using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession6.Smart_Delivery_Management_System
{
    internal struct DeliveryAddress
    {
        #region fields
        private string city;
        private string street;
        private int buildingnumber;
        #endregion

        #region ctors
        public DeliveryAddress(string City, string Street, int BuildingNumber)
        {
            city = City;
            street = Street;
            buildingnumber = BuildingNumber;
        }
        #endregion

        #region Methods
        public string GetFullAddress() => $"City: {city} , Street: {street} , Building Number: {buildingnumber} ";

        #endregion
    }
}
