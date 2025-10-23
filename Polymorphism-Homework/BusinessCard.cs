using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Homework
{
    internal class BusinessCard : Card

    {
        public BusinessCard(string cardNumber, string ownerName, double balance, double annualFee) :
            base(cardNumber, ownerName, balance, annualFee)
        {

        }

        public override void Withdraw(double amount)
        {
            int komissiya = 2;
            if (amount + komissiya > Balance)
            {
                Console.WriteLine("Yene pulun yoxdu kasib");
                return;
            }

            double cashback = amount * 0.02;
            Balance -= (amount + komissiya);
            Balance += cashback;

            Console.WriteLine($"Balansdan {amount} cixildi. {cashback} bonus geldi.Axirdan axira ingilise qayidiram. Currently Balance:{Balance}");        }
    }
}
