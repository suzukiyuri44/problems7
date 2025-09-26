using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace problems7
{

    class Labeltext 
    {
        
        
    }
       

    public partial class Form1 : Form
    {
        string str;

        public Form1()
        {
            InitializeComponent(); 

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputText = textBox1.Text;
            if (int.TryParse(inputText, out int number))
            {
                if (number < 5)
                {
                    if (number % 2 == 0)
                    {
                        label1.Text= ("5より小さい2の倍数");
                    }
                    else
                    {
                        label1.Text = ("5より小さい2の倍数ではない");
                    }
                }
                else
                {
                    if (number % 2 == 0)
                    {
                        label1.Text = ("5以上　2の倍数");

                    }
                    else
                    {
                        label1.Text = ("5以上　2の倍数ではない");
                    }
                }
            }
            else
            {
                label1.Text = ("数字を入力してください。");
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void a(object sender, PaintEventArgs e)
        {

        }



        private void button2_Click(object sender, EventArgs e)
        {
            string inputText2 = textBox2.Text;

            

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                label2.ForeColor = System.Drawing.Color.Yellow;
                label2.Text = ("空っぽ");
            }
            else 
            {
                //method呼び出し メソッド名（引数）
                Labeltextout(inputText2);
            }
               
        }
        public void Labeltextout(string str)
        {
            this.str = str;
            string target1 = "山";
            string target2 = "海";
            if (str.Contains(target1) && str.Contains(target2))
            {
                label2.ForeColor = System.Drawing.Color.Red;
                label2.Text = ("どちらも含まれている");
            }
            else if (str.Contains(target1))
            {
                label2.ForeColor = System.Drawing.Color.Green;
                label2.Text = ("山が含まれている");
            }
            else if (str.Contains(target2))
            {
                label2.ForeColor = System.Drawing.Color.Blue;
                label2.Text = ("海が含まれている");
            }
            else if (!str.Contains(target1) && !str.Contains(target2))
            {
                label2.ForeColor = System.Drawing.Color.Black;
                label2.Text = ("どちらも含まれてない");
            }
        }
    }
}
 
