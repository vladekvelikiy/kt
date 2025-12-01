using System;
using System.IO;
using System.Windows.Forms;

namespace SimpleTextFileApp
{
    public partial class MainForm : Form
    {
        private string filename = "data.txt";

        public MainForm()
        {
            InitializeComponent();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                File.WriteAllText(filename, txtInput.Text);
                MessageBox.Show("Данные сохранены");
                txtInput.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(filename))
                {
                    string data = File.ReadAllText(filename);
                    txtDisplay.Text = data;
                }
                else
                {
                    MessageBox.Show("Файл не найден");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении: " + ex.Message);
            }
        }
    }
}