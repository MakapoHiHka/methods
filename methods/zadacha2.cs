using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace methods
{
    public partial class zadacha2 : Form
    {
        public zadacha2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string password = textBox1.Text;
            ShowPasswordStrength(password);

        }

         private static bool CheckPasswordDigits(string password) {
            string pattern = "\\d";
            if (Regex.IsMatch(password, pattern))
            {
                return true;
            }
            return false;
         }

        private static bool CheckPasswordLength(string password) {
            string pattern = "(\\w|\\d){8,}";
            if (Regex.IsMatch(password, pattern))
            {
                return true;
            }
            return false;
        }

        private void ShowPasswordStrength(string password) {
            string verdict = "";
            int warnings = 0;
            if (!CheckPasswordDigits(password)) {
                warnings++;
                verdict += "Предложение: добавьте цифры в пароль\n";
            }
            if (!CheckPasswordLength(password)) {
                warnings++;
                verdict += "Предложение: Увеличьте длину пароля\n";
            }
            switch (warnings) { 
                case 0: verdict += "Пароль сильный"; break;
                case 1: verdict += "Пароль средний"; break;
                case 2: verdict += "Пароль слабый"; break;
            }
            label2.Text = verdict;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
