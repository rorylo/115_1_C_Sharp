using System;
using System.Windows.Forms;

namespace _123
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int inputValue;
            if (int.TryParse(txtOriginalValue.Text, out inputValue))
            {
                modifyValue(ref inputValue);
                lblOutputValue.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private void modifyValue(ref int inputValue)
        {
            inputValue *= 10;
            lblModifyingValueContent.Text = inputValue.ToString();
            
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
    }

