using System;
using System.Collections.Generic;
using DeliveryService.Models;
using DeliveryService.Interfaces;
namespace DeliveryService.Services
{
    public class DeliveryService
    {
        private List<Transport> transports = new List<Transport>();
        private List<Order> orders = new List<Order>();
        private List<Order> history = new List<Order>();
        private Dictionary<Order, Transport> communicationTransports = new Dictionary<Order, Transport>();

        public bool CommunicationTransports(Order order, Transport transport)
        {
            if (!transport.CanTake(order))
                return false;

            if (communicationTransports.ContainsKey(order))
                return false;

            communicationTransports.Add(order, transport);
            transport.Busy();
            return true;
        }

        public bool CompleteOrder(Order order, IPay payment)
        {
            if (!communicationTransports.ContainsKey(order))
                return false;

            Transport transport = communicationTransports[order];
            double cost = transport.CalculateCost(order);

            if (!payment.Pay(cost))
            {
                return false;
            }

            transport.Release();
            orders.Remove(order);
            history.Add(order);
            communicationTransports.Remove(order);

            return true;
        }

        public void AddTransport(Transport transport)
        {
            transports.Add(transport);
        }

        public void AddOrder(Order order)
        {
            orders.Add(order);
        }

      
        public void ShowOrders()
        {
            Console.WriteLine("Активні замовлення:");
            foreach (Order order in orders)
            {
                Console.WriteLine($"Номер: {order.Number}, Опис: {order.Description}");
            }
        }
        public void ShowHistory()
        {
            Console.WriteLine("Історія доставок:");
            foreach (Order order in history)
            {
                Console.WriteLine($"Номер: {order.Number}, Опис: {order.Description}");
            }
        }
        public void ShowDeliveryCosts(Order order)
        {
            Console.WriteLine($"Вартість доставки замовлення {order.Number}:");
            foreach (Transport transport in transports)
            {
                if (transport.CanTake(order))
                {
                    double cost = transport.CalculateCost(order);

                    Console.WriteLine($"{transport.Name}: {cost} грн");
                }
            }
        }
    }
}
