using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.ChekaevLA.Sprint6.Task0.V10.Lib;

namespace Tyuiu.ChekaevLA.Sprint6.Task0.V10
{
    public partial class FormMain : Form
    {
        
        public FormMain()
        {
            InitializeComponent();
            DataService dataService = new DataService();
            dataout_CLA.Text = Convert.ToString(dataService.Calculate(2));
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void photocondition_CLA_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void FAQ_CLA_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы АСОИУб-26-1 Чекаев Лев Анатольевич", "Сообщение", MessageBoxButtons.OK);
        }
    }
}
