using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpenseTracker
{
    public partial class ExpenseDetails : Form
    {
        public ExpenseDetails()
        {
            InitializeComponent();
            CalculateExpenseDetails();
        }

        /// <summary>
        /// close window 
        /// </summary>
        private void CloseButtonClick(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Calculate the expense details and set the labels accordingly 
        /// </summary>
        private void CalculateExpenseDetails()
        {

            //Check if there are any expenses in the list
            //if there are no expenses set labels to N/A and return
            if (Form1.expenses.Count == 0)
            {
                mostExpensiveOutputLabel.Text = "N/A";
                leastExpensiveOutputLabel.Text = "N/A";
                spentLeastOnOutputLabel.Text = "N/A";
                spentMostOnOutputLabel.Text = "N/A";
                return;
            }
            else
            {
                ///get the string value of the description and cost of the most and least expensive expense
                String mostExpensiveExpense = "Spent $" + Form1.expenses.OrderByDescending(expense => expense.Amount).First().Amount + " on " + Form1.expenses.OrderByDescending(expense => expense.Amount).First().Description;
                String leastExpensiveExpense = "Spent $" + Form1.expenses.OrderBy(expense => expense.Amount).First().Amount + " on " + Form1.expenses.OrderBy(expense => expense.Amount).First().Description;
                //change the text of the labels to show the least and most expensive expense description
                mostExpensiveOutputLabel.Text = mostExpensiveExpense;
                leastExpensiveOutputLabel.Text = leastExpensiveExpense;

                //calculate the highest and lowest expense days and change the text of the labels 
                //group the expenses by date and order them by the sum of the amounts, then take the first group and get the key (date)
                spentLeastOnOutputLabel.Text = Form1.expenses.GroupBy(expense => expense.Date)
                    .OrderBy(group => group.Sum(expense => expense.Amount))
                    .First().Key;
                spentMostOnOutputLabel.Text = Form1.expenses.GroupBy(expense => expense.Date)
                    .OrderByDescending(group => group.Sum(expense => expense.Amount))
                    .First().Key;
            }
        }
    }
}
