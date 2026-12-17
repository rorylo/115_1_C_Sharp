using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The CupsToOunces method accepts a number
        // of cups as an argument and returns the
        // equivalent number of fluid ounces.
     

        private void convertButton_Click(object sender, EventArgs e)
        {
            double cups; //儲存杯數.

            if (double.TryParse(cupsTextBox.Text, out cups)) //嘗試將使用者輸入的杯數轉換為double型別
            {
                double ounces = CupsToOunces(cups); //呼叫CupsToOunces方法計算盎司數

                ouncesLabel.Text = ounces.ToString("F2");
            }
            else
            {
                // Display an error message.
                MessageBox.Show("請輸入有效杯數");
            }
        }

        private double CupsToOunces(double cups)
        {
            return cups * 8;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void cupsTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
