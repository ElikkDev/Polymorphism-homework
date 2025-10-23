using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Homework
{
    internal class Card
    {
        private string _сardNumber;
        private string _ownerName;
        private double _balance;
        private double _annualFee;
        

        public string CardNumber
        {
            get{ return _сardNumber; }
            
        }

        public string OwnerName 
        {
            get { return _ownerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _ownerName = value;
                else
                    Console.WriteLine("Owner can not be empty");
            }
        }

        public double Balance 
        {
            get { return _balance; }
            protected set
            {
                if (value >= 0)
                    _balance = value;
            }
        }

        public double AnnualFee 
        { 
            get { return _annualFee; }
            set
            {
                if (value >= 0)
                    _annualFee = value;
            }
        }

        public Card(string cardNumber, string ownerName, double balance, double annualFee) 
        {
            _сardNumber = cardNumber;
            _ownerName = ownerName;
            _balance = balance;
            AnnualFee = annualFee; 
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
            else
            {
                Console.WriteLine("Input norm amount");
            }
        }
        
        public virtual void Withdraw(double amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Ay kasib");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"balansdan pul {amount} cixd. Balansin {Balance}");
            }
        } 

    }
}
