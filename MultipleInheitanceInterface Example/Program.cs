using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultipleInheitanceInterface_Example
{
    interface IpaymentGateway
    {
        void processPayment();
    }
    class paypalGateway : IpaymentGateway
    {
        public void processPayment()
        {
            Console.WriteLine("Payment process is through PayPal");
        }

    }
    class UPIgateway : IpaymentGateway
    {
        public void processPayment()
    {
        Console.WriteLine("Payment process is through UPIgateWay");
    }
}
    class CreditCard:IpaymentGateway
    {
        public void processPayment()
        {
            Console.WriteLine("Payment process is through CreditCard");
        }
    }
    class Debitcard:IpaymentGateway
    {
        public void processPayment()
        {
            Console.WriteLine("Payment process is through Debitcard");
        }
    }
    class netBanking:IpaymentGateway
    {
        public void processPayment()
        {
            Console.WriteLine("Payment process is through NetBanking");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            IpaymentGateway obj = new paypalGateway();
            obj.processPayment();
            obj = new UPIgateway();
            obj.processPayment();
            obj= new CreditCard();
            obj.processPayment();
            obj= new Debitcard();
            obj.processPayment();
            obj = new netBanking();
            obj.processPayment();


        }
    }
}
