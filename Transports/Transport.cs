using System;
using System.Collections.Generic;
using System.Text;
namespace DeliveryService.Models
{
    public abstract class Transport
    {
        public string Name { get; private set; }
        public bool FreeTransport { get; private set; }
        public Transport(string name)
        {
            Name = name;
            FreeTransport = true;
        }

 
        public abstract double CalculateCost(Order order);

      
        public virtual bool CanTake(Order order)
        {
            if (order == null)
                return false;

            if (!FreeTransport)
                return false;

            if (order.Weight <= 0 || order.Distance <= 0)
                return false;

            return true;
        }


        public void Busy()
        {
            FreeTransport = false;
        }

        public void Release()
        {
            FreeTransport = true;
        }
    }
}
