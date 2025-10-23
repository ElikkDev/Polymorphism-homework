using System;
using Polymorphism_Homework;

namespace Polymorphism_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Muellim birden yoxlamag istesez birinci kart oz kartimdi atin yoxluyun :-) //
            Card standard = new StandardCard("4098 5844 9436 6642", "Elcan", 1000, 10);
            Card premium = new PremiumCard("2345 5467 6789 1234", "Aysel", 6000, 20);
            Card business = new BusinessCard("5289 6788 6789 6789", "Murad", 2000, 15);

            standard.Withdraw(200);
            premium.Withdraw(300);
            business.Withdraw(500);
            standard.Deposit(150);
            premium.Deposit(1000);
        }
    }
}
