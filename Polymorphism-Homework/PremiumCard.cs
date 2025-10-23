using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Homework
{
    internal class PremiumCard:Card
    {   
        private double _monthlyLimit = 5000;
        private double _xercler = 0;

        public PremiumCard(string cardNumber, string ownerName, double balance, double annualFee) 
            : base(cardNumber, ownerName, balance, annualFee)
        {

        }

        public override void Withdraw(double amount)
        {
           if (amount > Balance)
           {
                Console.WriteLine(" Olde Kasib");
                return;
           }

           if (_xercler + amount > _monthlyLimit)
            {
                Console.WriteLine("Limitden kecdin");
                return;
            }

            double cashback = amount * 0.03;
            Balance -= amount;
            Balance += cashback;
            _xercler += amount;
            Console.WriteLine($"{amount} cixildi.Cashback {cashback} geldi. Balance: {Balance}");
          
        }

    }
}
