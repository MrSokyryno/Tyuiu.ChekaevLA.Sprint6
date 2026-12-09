using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.ChekaevLA.Sprint6.Task6.V10.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.ChekaevLA.Sprint6.Task6.V10
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        string openFilePath;
        DataService ds = new DataService();

        // Кнопка открытия файла через OpenFileDialog
        private void buttonOpenFile_Click(object sender, EventArgs e)
        {

        }

        // Кнопка выполнения обработки
        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePath))
            {
                textBox1.Text = ds.CollectTextFromFile(openFilePath);
            }
        }

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы АСОИУб-26-1 Чекаев Лев Анатольевич", "Сообщение", MessageBoxButtons.OK);
        }

        private void button2_MouseCaptureChanged(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialog1.FileName;
                textBox1.Text = File.ReadAllText(openFilePath);
                button2.Enabled = true;
            }
        }
    }
}