using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lottery_Numbers
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            int[] lotteryNumbers = new int[5];
            Label[] showLabels = { firstLabel, secondLabel, thirdLabel, fourthLabel, fifthLabel };

            Random random = new Random();

            for (int i = 0; i < lotteryNumbers.Length; i++)
            {
                lotteryNumbers[i] = random.Next(1, 50); // Generate a random number between 1 and 49
            }
            Array.Sort(lotteryNumbers);

            for (int i = 0; i < showLabels.Length; i++)
            {
               showLabels[i].Text = lotteryNumbers[i].ToString();
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void secondLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
