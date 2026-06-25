using System;
using System.Windows.Forms;

namespace TasksApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void SayHelloTo(string name)
        {
            listBoxHello.Items.Add("Hello, " + name + "!");
        }

        private void buttonHello_Click(object sender, EventArgs e)
        {
            SayHelloTo(textBoxName.Text);
        }

        void CalculateAge(int birthYear, int currentYear)
        {
            int age = currentYear - birthYear;
            labelResult.Text = "Возраст: " + age + " лет";
        }

        private void buttonAge_Click(object sender, EventArgs e)
        {
            int birthYear = Convert.ToInt32(textBoxBirthYear.Text);
            int currentYear = Convert.ToInt32(textBoxCurrentYear.Text);

            CalculateAge(birthYear, currentYear);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SayHelloTo("Tom");
            SayHelloTo("Bob");
            SayHelloTo("Alice");

            CalculateAge(1990, 2024);
        }
    }
}