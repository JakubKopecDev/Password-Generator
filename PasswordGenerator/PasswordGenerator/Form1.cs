using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TextCopy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace PasswordGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int number = (int)numofc.Value;
            char[] password = new char[number];
            Random rand = new Random();

            for (int i = 0; i < number; i++)
            {
                int numberRand;
                
                if (i % 2 == 0) { 
                    numberRand = rand.Next(33, 65);
                    password[i] = (char)numberRand;

                }else
                {
                    numberRand = rand.Next(65, 123);
                    password[i] = (char)numberRand;
                }
                

            }

            String password_final = string.Join("", password);
            passwordOut.Text = password_final;
          
        }


        private void button2_Click(object sender, EventArgs e)
        {
            String password_final = passwordOut.Text;
            ClipboardService.SetText(password_final);
        }
    }
}
