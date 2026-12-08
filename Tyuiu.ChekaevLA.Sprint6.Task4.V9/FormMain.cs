using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ChekaevLA.Sprint6.Task4.V9.Lib;

namespace Tyuiu.ChekaevLA.Sprint6.Task4.V9
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            DataService ds = new DataService();

            // Настраиваем подписи осей и тип графика (гладкая кривая или ломаная)
            chart1.ChartAreas[0].AxisX.Title = "Ось X";
            chart1.ChartAreas[0].AxisY.Title = "Ось Y";
            chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            chart1.Series[0].BorderWidth = 3;

            // Очищаем старые точки перед новым построением
            chart1.Series[0].Points.Clear();

            int startStep = -5;
            int stopStep = 5;

            double[] valueArray = ds.GetMassFunction(startStep, stopStep);

            // Настраиваем график
            chart1.ChartAreas[0].AxisX.Title = "Ось X";
            chart1.ChartAreas[0].AxisY.Title = "Ось Y";
            chart1.Series[0].ChartType = SeriesChartType.Spline;
            chart1.Series[0].BorderWidth = 3;

            // Очищаем старые данные
            chart1.Series[0].Points.Clear();

            // Заполняем TextBox и строим график по точкам
            int count = 0;
            for (int x = startStep; x <= stopStep; x++)
            {
                textBox1.AppendText($"x = {x,3} | y = {valueArray[count]}{Environment.NewLine}");
                chart1.Series[0].Points.AddXY(x, valueArray[count]);
                count++;
            }

            // Сохраняем результат в файл OutPutFileTask4V9.txt
            string path = Path.Combine(Directory.GetCurrentDirectory(), "OutPutFileTask4V9.txt");
            File.WriteAllText(path, textBox1.Text);
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы АСОИУб-26-1 Чекаев Лев Анатольевич", "Сообщение", MessageBoxButtons.OK);
        }
    }
}
