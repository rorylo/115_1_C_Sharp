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

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The GetFileName method gets a filename from the
        // user and assigns it to the variable passed as
        // an argument.

        // The GetCountries method accpets a filename as an
        // argument. It opens the specified file and displays
        // its contents in the countriesListBox control.
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string filename; // To hold the file name

            GetFileName(out filename);
            GetCountries(filename);

        }
        private void GetFileName(out string filename) //取得檔案名稱
        {
            if (openFile.ShowDialog() == DialogResult.OK)//顯示開啟檔案對話方塊
            {
                filename = openFile.FileName;//取得檔案名稱
            }
            else
            {
                filename = string.Empty;//如果使用者按下取消，則將檔案名稱設為空字串
            }

        }
        private void GetCountries(string filename) //取得國家資料
        {
            try
            {
                string countryName; // To hold a country name
                StreamReader inputFile = File.OpenText(filename);//開啟檔案

                countriesListBox.Items.Clear();//清除清單方塊中的項目

                while (!inputFile.EndOfStream)//如果檔案尚未結束，則讀取檔案中的每一行
                {
                    countryName = inputFile.ReadLine();//讀取檔案中的每一行
                    countriesListBox.Items.Add(countryName);//將讀取到的國家名稱加入清單方塊中
                }
                inputFile.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void countriesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
