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
    public partial class zadacha1 : Form
    {
        public zadacha1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double price;
            try
            {
                price = Convert.ToDouble(textBox1.Text);
            }
            catch {
                setAnswer("Ошибка ввода");
                return;
            }
            if (price < 1000) {
                setAnswer("Цена: " + price.ToString());
                return;
            }
            if (price < 5000) {
                setAnswer("Цена: " + skidka(price, 5).ToString());
                return;
            }
            setAnswer("Цена: " + skidka(price, 10).ToString());
        }
        private double skidka(double price, double percent) {
            return price * (1 - percent / 100);
        }
        private void setAnswer(String ans) {
            label2.Text = ans;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
