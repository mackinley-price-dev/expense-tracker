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
    public partial class AddNewExpense : Form
    {
        public AddNewExpense()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Close window 
        /// </summary>
        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Save the new expense to the list of expenses in Form1 and reset the input fields if the user wants to add another expense
        /// </summary>
        private void confirmButton_Click(object sender, EventArgs e)
        {
            //default value for amount input box 
            decimal defaultAmount = amountUpDown.Minimum;
            //grab data from GUI 
            string expenseDescription = descriptionInput.Text;
            double expenseAmount = (double)amountUpDown.Value;
            string expenseDate = dateInput.Value.ToString("MMMM d, yyyy");

            //Check if the expense description is empty 
            if(descriptionInput.Text == "")
            {
                MessageBox.Show("Please enter a description for the expense", "Warning!");
                return;
            }
            //Check if expense is already in the list
            foreach (Expense expense in Form1.expenses)
            {
                if (expense.Description.ToLower().Trim() == expenseDescription.ToLower().Trim())
                {
                    MessageBox.Show("An expense with that description already exists", "Warning!");
                    return;
                }
            }
            //Add to expense List 
            Expense newExpense = new Expense(expenseDate, expenseDescription, expenseAmount);
            Form1.expenses.Add(newExpense);

            //Show success message and ask if user wants to add another expense
            DialogResult result = MessageBox.Show("Expense added successfully! \nAdd another expense?", "Success", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                //Reset input fields to default values
                dateInput.Value = DateTime.Today;
                descriptionInput.Text = "";
                amountUpDown.Value = defaultAmount;
            }
            else
            {
                Close();
            }
        }

    }
}
