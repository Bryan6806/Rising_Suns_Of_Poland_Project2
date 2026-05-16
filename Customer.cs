using System;

namespace Rising_Suns_Of_Poland_Project2
{
    public class Customer
    {
        private string _name;

        private double _balance;

        private double _savings;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public double Balance
        {
            get { return _balance; }
            set { _balance = value; }
        }

        public double Savings
        {
            get { return _savings; }
            set { _savings = value; }
        }

        public bool Deposit(double Amount)
        {
            if (Amount <= 0)
            {
                return false;
            }

            Balance += Amount;

            return true;
        }

        public bool Withdraw(double Amount)
        {
            if (Amount <= 0 || Amount > Balance)
            {
                return false;
            }

            Balance -= Amount;

            return true;
        }

        public bool Move_To_Savings(double Amount)
        {
            if (Amount <= 0 || Amount > Balance)
            {
                return false;
            }

            Balance -= Amount;

            Savings += Amount;

            return true;
        }
    }
}