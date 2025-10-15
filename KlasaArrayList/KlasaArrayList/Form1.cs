using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;

namespace KlasaArrayList
{
    public partial class Form1 : Form
    {
        ArrayList listaAutomobila = new ArrayList();
        public Form1()
        {
            InitializeComponent();
        }

        class Automobil

        {

            private string marka;

            public Automobil(string m)

            {

                marka = m;

            }

            public string DajMarku()

            {

                return marka;

            }

        }
        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Automobil a = new Automobil(textBox1.Text);
            listaAutomobila.Add(a);
            richTextBox1.AppendText

(listaAutomobila.IndexOf(a) + 1 + ". " + a.DajMarku() + "\n");

            textBox1.Enabled = false;
            button2.Enabled = false;
            
            textBox1.Clear();  
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }
    }
}
