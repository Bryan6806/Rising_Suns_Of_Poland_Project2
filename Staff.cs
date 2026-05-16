using System;

namespace Rising_Suns_Of_Poland_Project2
{
    public class Staff
    {
        private double _salaryPerHour;

        private double _normalHours;

        private double _overtimeHours;

        private double _totalSalary;

        public double SalaryPerHour
        {
            get { return _salaryPerHour; }
            set { _salaryPerHour = value; }
        }

        public double NormalHours
        {
            get { return _normalHours; }
            set { _normalHours = value; }
        }

        public double OvertimeHours
        {
            get { return _overtimeHours; }
            set { _overtimeHours = value; }
        }

        public double TotalSalary
        {
            get { return _totalSalary; }
            set { _totalSalary = value; }
        }

        public void Add_Work_Hours
        (
            double Normal,
            double Overtime
        )
        {
            NormalHours += Normal;

            OvertimeHours += Overtime;

            double NormalSalary =
                Normal * SalaryPerHour;

            double OvertimeSalary =
                Overtime * (SalaryPerHour * 1.4);

            TotalSalary +=
                NormalSalary + OvertimeSalary;
        }

        public void Pay_Salary()
        {
            TotalSalary = 0;

            NormalHours = 0;

            OvertimeHours = 0;
        }
    }
}