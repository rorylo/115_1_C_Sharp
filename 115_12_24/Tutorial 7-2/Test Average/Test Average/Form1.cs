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

namespace Test_Average
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The Average method accepts an int array argument
        // and returns the Average of the values in the array.
        private double Average(int[] scores)
        {
            double total = 0;
            for (int index = 0; index < scores.Length; index++)
            {
                total += scores[index];
            }
            return total / scores.Length;
        }

        // The Highest method accepts an int array argument
        // and returns the highest value in that array.
        private int Highest(int[] scores)
        {
           int highest = scores[0];
            for (int index = 1; index < scores.Length; index++)
            {
                if (scores[index] > highest)
                {
                    highest = scores[index];
                }
            }
            return highest;
        }

        // The Lowest method accepts an int array argument
        // and returns the lowest value in that array.
        private int Lowest(int[] scores)
        {
           int lowest = scores[0];
            for (int index = 1; index < scores.Length; index++)
            {
                if (scores[index] < lowest)
                {
                    lowest = scores[index];
                }
            }
            return lowest;
        }

        private void getScoresButton_Click(object sender, EventArgs e)
        {
           try
           {
                
                int[] scores = new int[10];
                int highestScore;
                int lowestScore;
                double averageScore;
                int index;
                StreamReader inputFile;
                
                inputFile = File.OpenText("Scores.txt");

                while (!inputFile.EndOfStream && index < scores.Length)
                {
                    for (index = 0; index < scores.Length; index++)
                    {
                        scores[index] = int.Parse(inputFile.ReadLine());
                        index++;
                    }
                }

                inputFile.Close();

                testScoresListBox.Items.Clear();

                foreach (int score in scores)
                {
                    testScoresListBox.Items.Add(score);
                }

                highestScore = Highest(scores);
                lowestScore = Lowest(scores);
                averageScore = Average(scores);

                highestScoreLabel.Text = highestScore.ToString();
                lowestScoreLabel.Text = lowestScore.ToString();
                averageScoreLabel.Text = averageScore.ToString();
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

        private void testScoresListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
