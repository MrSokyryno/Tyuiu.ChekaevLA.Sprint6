using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.ChekaevLA.Sprint6.Task3.V17.Lib;

namespace Tyuiu.ChekaevLA.Sprint6.Task3.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            dataGridView1.ColumnCount = 5;
            dataGridView1.RowCount = 5;
            DataService dataService = new DataService();
            int[,] matrix = {
                { 22,32,-16,24,27 },
                { 3,-20,24,-20,25 },
                { 21,17,-8,-19,17 },
                { 8,22,28,27,19 },
                { 11,20,12,27,29 }
            };
            matrix = dataService.Calculate(matrix);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы АСОИУб-26-1 Чекаев Лев Анатольевич", "Сообщение", MessageBoxButtons.OK);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}
