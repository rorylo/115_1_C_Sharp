using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // Constant field for the contribution rate
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            InitializeComponent();
        }

        // The InputIsValid method converts the user input and stores
        // it in the arguments (passed by reference). If the conversion
        // is successful, the method returns true. Otherwise it returns
        // false.
        

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay = 0m, bonus =0m; //按下計算按鈕後，將使用者輸入的總薪資和獎金轉換為 decimal 型別，並存儲在 grossPay 和 bonus 變數中。

            if (InputIsValid(ref grossPay, ref bonus))
            {
               decimal contribution = calculateContribution(grossPay, bonus);
                contributionLabel.Text = contribution.ToString("c");
            }


        }

        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)//檢查使用者輸入的總薪資和獎金是否為有效的數字，如果是，則將其轉換為 decimal 型別並存儲在 grossPay 和 bonus 變數中，並返回 true；否則，顯示錯誤訊息並返回 false。
        {
            bool isValid = true;
            if (decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                if (decimal.TryParse(bonusTextBox.Text, out bonus))
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("請輸入有效的獎金數字。", "輸入錯誤");
                    clearInterface();
                }
            }
            else
            {
                isValid = false;
                MessageBox.Show("請輸入有效的總薪資數字。", "輸入錯誤");
                clearInterface();
            }
           
            return isValid;
        }
        private decimal calculateContribution(decimal grossPay, decimal bonus)//計算總薪資和獎金的 5% 貢獻金額，並返回計算結果。
        {
            return (grossPay + bonus) * CONTRIB_RATE;
        }
        private void clearInterface()
        {
            grossPayTextBox.Clear();
            bonusTextBox.Clear();
            contributionLabel.Text = "";
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void grossPayTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
