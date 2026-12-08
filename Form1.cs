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
    public partial class Form1 : Form
    {

        //List of expenses
        static public BindingList<Expense> expenses = new BindingList<Expense>()
        {
            new Expense("November 15, 2026", "Groceries", 150.75),
            new Expense("November 16, 2026", "Gas", 50.00),
            new Expense("November 17, 2026", "Utilities", 100.00),
            new Expense("November 18, 2026", "Dining Out", 75.25),
        };

        public Form1()
        {
            InitializeComponent();
            dataGridView.DataSource = expenses;
            CalculateExpenses();
        }

        /// <summary>
        /// Show add expense form
        /// </summary>
        private void addExpenseButton_Click(object sender, EventArgs e)
        {
            AddNewExpense addExpenseModel = new AddNewExpense();
            addExpenseModel.ShowDialog();
        }

        /// <summary>
        /// Remove the selected expense from the list 
        /// </summary>
        private void removeExpenseButton_Click(object sender, EventArgs e)
        {
            //Warning incase nothing is selected 
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an expense to remove", "Warning");
                return;
            }
            //remove the selected expense from the list
            int selectedIndex = dataGridView.SelectedRows[0].Index;
            expenses.RemoveAt(selectedIndex);
            //update the total expenses and net balance
            CalculateExpenses();
        }

        /// <summary>
        /// Calculate expenses and net balance and update the labels on the form
        /// </summary>
        public void CalculateExpenses()
        {
            //fields
            double totalExpenses = 0;
            double budgetBalance = (double)budgetUpDown.Value;
            //loop thorugh each amount in expenses and add them together
            foreach (Expense item in expenses)
            {
                totalExpenses += item.Amount;
            }
            double netBalance = budgetBalance - totalExpenses;
            // change the text of the labels to show the total expenses and net balance
            netOutputLabel.Text = $"{netBalance:C}";
            expensesOutputLabel.Text = $"{totalExpenses:C}";
        }

        /// <summary>
        /// Update the total expenses when a new item is added 
        /// </summary>
        private void UpdateExpenses(object sender, DataGridViewRowsAddedEventArgs e)
        {
            CalculateExpenses();
        }

        /// <summary>
        /// Calculate the expenses when the budget is changed 
        /// </summary>
        private void budgetUpDown_ValueChanged(object sender, EventArgs e)
        {
            CalculateExpenses();
        }

        /// <summary>
        /// show the expense details form when the details button is clicked
        /// </summary>
        private void detailsButton_Click(object sender, EventArgs e)
        {
            ExpenseDetails expenseDetails = new ExpenseDetails();
            expenseDetails.ShowDialog();
        }

        /// <summary>
        /// when the visualisation button is clicked open the visualisation form 
        /// if no expenses have been added show a message box and close
        /// </summary>
        private void visualisationButton_Click(object sender, EventArgs e)
        {
            //if no expenses have been added show a message box and close 
            if (Form1.expenses.Count == 0)
            {
                MessageBox.Show("No expenses to visualise", "Warning");
                return;
            }
            //open the visualisation form
            Visualisation visualisation = new Visualisation();
            visualisation.ShowDialog();
        }
    }
}
