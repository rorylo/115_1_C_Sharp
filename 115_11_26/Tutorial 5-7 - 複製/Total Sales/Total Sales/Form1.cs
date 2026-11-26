using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 計算按鈕點擊事件處理
            try
            {
                StreamReader inputFile;
                decimal total = 0m;
                decimal sales;

                //inputFile = File.OpenText("Sales.txt");

                openFile.InitialDirectory = "C:\\Users\\m303\\Downloads\\date";

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    inputFile = File.OpenText(openFile.FileName);
                    

                    while (!inputFile.EndOfStream)
                    {
                        if (decimal.TryParse(inputFile.ReadLine(), out sales))
                        {
                            total += sales;
                        }
                        else
                        {
                            MessageBox.Show("檔案中包含無效的銷售額數據。");
                            inputFile.Close();
                            return;
                        }
                    }
                    inputFile.Close();
                    totalLabel.Text = total.ToString("C");
                }
                else
                {
                    MessageBox.Show("未選擇檔案。");
                    return;
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生錯誤: {ex.Message}");
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }
    }
}
