using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PK11
{
    public partial class CapchForm : Form
    {
        public CapchForm()
        {
            InitializeComponent();
        }

        private string Captch;

        private void CapchForm_Load(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void textBoxCaptch_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCaptch.Text == Captch)
                Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void CreateCaptch()
        {
            timer1.Stop();
            string combination = "1234567890АБВГДЕЁЖЗИКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзиклмнопрстуфхцчшщъыьэюя";
            Captch = null;
            Random rand = new Random();
            for (int i = 0; i < 5; i++)
                Captch += combination[rand.Next(combination.Length)];
            labelCaptcha.Text = Captch;
            timer1.Start();
        }
    }
}
