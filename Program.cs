using DeliveryService.Interfaces;
using DeliveryService.Models;
using DeliveryService.Payments;
using DeliveryService.Services;
using System;
namespace DeliveryService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryService.Services.DeliveryService ds =
            new DeliveryService.Services.DeliveryService();
            Car car = new Car();
            ds.AddTransport(car);
            Truck truck = new Truck();
            ds.AddTransport(truck);
            Bike bike = new Bike();
            ds.AddTransport(bike);

            Order order1 = new Order(1, "Косметика", 2, 7);
            ds.AddOrder(order1);
            Order order2 = new Order(2, "Техніка", 93, 9);
            ds.AddOrder(order2);
            Order order3 = new Order(3, "Продукти", 4, 6);
            ds.AddOrder(order3);
            
            Console.WriteLine("Вартість Доставки: ");

            ds.ShowDeliveryCosts(order1);
            ds.ShowDeliveryCosts(order2);
            ds.ShowDeliveryCosts(order3);
           

            Console.WriteLine("\nПризначення Транспорту: ");
            bool result1 = ds.CommunicationTransports(order1, bike);
            if (result1)
                Console.WriteLine("Для замовлення 1 призначено: Велосипед ");
            else
                Console.WriteLine("Не вдалося призначити Велосипед");

            bool result2 = ds.CommunicationTransports(order2, truck);
            if (result2)
                Console.WriteLine("Для замовлення 2 призначено:Вантажівку  ");
            else
                Console.WriteLine("Не вдалося призначити Вантажівку");

            bool result3 = ds.CommunicationTransports(order3, car);
            if (result3)
                Console.WriteLine("Для замовлення 3 призначено: Машину ");
            else
                Console.WriteLine("Не вдалося призначити Машину");


            Console.WriteLine("\nЗавершення Доставки: ");


            CashPayment cash = new CashPayment();
            CardPayment card = new CardPayment();

            bool delivery1 = ds.CompleteOrder(order1, card);
            if (delivery1)
                Console.WriteLine("Замовлення 1 доставлено!");
            else
                Console.WriteLine("Не вдалося завершити замовлення 1");

            bool delivery2 = ds.CompleteOrder(order2, cash);
            if (delivery2)
                Console.WriteLine("Замовлення 2 доставлено!");
            else
                Console.WriteLine("Не вдалося завершити замовлення 2");

            bool delivery3 = ds.CompleteOrder(order3, cash);
            if (delivery3)
                Console.WriteLine("Замовлення 3 доставлено!");
            else
               Console.WriteLine("Не вдалося завершити замовлення 3");

            ds.ShowOrders();
            ds.ShowHistory();

        }
    }
}
