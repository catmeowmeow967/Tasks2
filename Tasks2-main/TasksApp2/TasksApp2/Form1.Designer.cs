
using System.Security.Cryptography;

namespace TasksApp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Button buttonHello;
        private System.Windows.Forms.ListBox listBoxHello;

        private System.Windows.Forms.TextBox textBoxBirthYear;
        private System.Windows.Forms.TextBox textBoxCurrentYear;
        private System.Windows.Forms.Button buttonAge;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.buttonHello = new System.Windows.Forms.Button();
            this.listBoxHello = new System.Windows.Forms.ListBox();
            this.textBoxBirthYear = new System.Windows.Forms.TextBox();
            this.textBoxCurrentYear = new System.Windows.Forms.TextBox();
            this.buttonAge = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // label1
            this.label1.Location = new System.Drawing.Point(30, 10);
            this.label1.Text = "Введите имя:";

            // textBoxName
            this.textBoxName.Location = new System.Drawing.Point(30, 30);
            this.textBoxName.Size = new System.Drawing.Size(150, 23);

            // buttonHello
            this.buttonHello.Location = new System.Drawing.Point(200, 30);
            this.buttonHello.Size = new System.Drawing.Size(120, 25);
            this.buttonHello.Text = "Say Hello";
            this.buttonHello.Click += new System.EventHandler(this.buttonHello_Click);

            // listBoxHello
            this.listBoxHello.Location = new System.Drawing.Point(30, 70);
            this.listBoxHello.Size = new System.Drawing.Size(290, 80);

            // label2
            this.label2.Location = new System.Drawing.Point(30, 160);
            this.label2.Text = "Год рождения:";

            // textBoxBirthYear
            this.textBoxBirthYear.Location = new System.Drawing.Point(30, 180);
            this.textBoxBirthYear.Size = new System.Drawing.Size(120, 23);

            // textBoxCurrentYear
            this.textBoxCurrentYear.Location = new System.Drawing.Point(170, 180);
            this.textBoxCurrentYear.Size = new System.Drawing.Size(120, 23);

            // buttonAge
            this.buttonAge.Location = new System.Drawing.Point(30, 220);
            this.buttonAge.Size = new System.Drawing.Size(260, 30);
            this.buttonAge.Text = "Рассчитать возраст";
            this.buttonAge.Click += new System.EventHandler(this.buttonAge_Click);

            // labelResult
            this.labelResult.Location = new System.Drawing.Point(30, 260);
            this.labelResult.Size = new System.Drawing.Size(260, 25);
            this.labelResult.Text = "Возраст:";

            // Form1
            this.ClientSize = new System.Drawing.Size(360, 320);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.buttonHello);
            this.Controls.Add(this.listBoxHello);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxBirthYear);
            this.Controls.Add(this.textBoxCurrentYear);
            this.Controls.Add(this.buttonAge);
            this.Controls.Add(this.labelResult);

            this.Text = "Задания C#";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}