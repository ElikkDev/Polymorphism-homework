using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Homework
{
    internal class StandardCard : Card
    {
        public StandardCard(string cardNumber, string ownerName, double balance, double annualFee) : 
            base(cardNumber, ownerName, balance, annualFee)
        {

        }

        public override void Withdraw(double amount)
        {
            if(amount > Balance)
            {
                Console.WriteLine("Aye pulun yoxdu kasib");
                return;
            }

            double cashback = amount * 0.01;
            Balance -= amount;
            Balance += cashback;
            Console.WriteLine($"{amount} cixildi. ADV illik {cashback} gelib. Indiki kasibskoy sot {Balance}");
        }



    }
}
