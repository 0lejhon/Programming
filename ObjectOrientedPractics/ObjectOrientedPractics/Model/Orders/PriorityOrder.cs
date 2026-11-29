using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Model.Orders
{
    public class PriorityOrder : Order
    {
        private DateTime _desiredDeliveryDate;
        private DeliveryTime _desiredDeliveryTime;

        public DateTime DesiredDeliveryDate
        {
            get { return _desiredDeliveryDate; }
            set { _desiredDeliveryDate = value; }
        }

        public DeliveryTime DesiredDeliveryTime
        {
            get { return _desiredDeliveryTime; }
            set { _desiredDeliveryTime = value; }
        }

        public PriorityOrder()
        {
            DesiredDeliveryDate = DateTime.Today;
            DesiredDeliveryTime = DeliveryTime.From9To11;
        }

        public PriorityOrder(int id, Address address, List<Item> items, OrderStatus status, DateTime desiredDeliveryDate, DeliveryTime desiredDeliveryTime) : base(id, address, items, status)
        {
            DesiredDeliveryDate = desiredDeliveryDate;
            DesiredDeliveryTime = desiredDeliveryTime;
        }
    }
}
