using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace methods
{
    public partial class zadacha3 : Form
    {
        public zadacha3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            converToF();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            converToC();
        }

        private double getInputText()
        {
            double temp = 0;
            try
            {
                temp = Convert.ToDouble(textBox1.Text);
            }
            catch {
                showAnswer("Введите что-то другое!");
            }
            return temp;
        }

        private void showAnswer(string ans) { 
            label2.Text = ans;
        }

        private void converToF()
        {
            showAnswer("Это получается "+ (getInputText()*1.8+32).ToString() +"°F");
        }

        private void converToC()
        {
            showAnswer("Это получается " + ((getInputText()-32) / 1.8).ToString() + "°C");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
