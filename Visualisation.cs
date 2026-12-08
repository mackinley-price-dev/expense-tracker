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
    public partial class Visualisation : Form
    {
        public Visualisation()
        {
            InitializeComponent();
            SetVisualisation();
        }

        /// <summary>
        /// close window on button click 
        /// </summary>
        private void CloseButtonClick(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Fill the chart with the expenses from the list of expenses in Form1
        /// </summary>
        private void SetVisualisation()
        {
                //populate the chart with the expenses 
                foreach (Expense expense in Form1.expenses)
                {
                    //make the date the right format for the chart
                    DateTime chartDate = DateTime.Parse(expense.Date);
                    //add the expense to the chart
                    expenseChart.Series["Expenses"].Points.AddXY(chartDate, expense.Amount);
                }
        }
    }
}
