using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker
{
    public class Expense
    {
        //Fields
        string date;
        string description;
        double amount;

        //Properties - getters and setters
        // Datagrid can only be connected to properties, not fields
        public string Date { get => date; set => date = value; }
        public string Description { get => description; set => description = value; }
        public double Amount { get => amount; }


        //Constructor - create new expense object
        public Expense(string date, string description, double amount)
        {
            this.date = date;
            this.description = description;
            this.amount = amount;
        }
    }
}
