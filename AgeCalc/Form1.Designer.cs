using System;
using System.Drawing;
using System.Windows.Forms;


namespace AgeCalc
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btn1990;
        private Button btn2005;
        private Button btn1990Short;
        private Button btn2005Short;
        private Button btnClear;
        private Label lblResult;
        private Label lblShortResult;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btn1990 = new Button();
            this.btn2005 = new Button();
            this.btn1990Short = new Button();
            this.btn2005Short = new Button();
            this.btnClear = new Button();
            this.lblResult = new Label();
            this.lblShortResult = new Label();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            this.label1.Location = new Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(201, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Калькулятор возраста";

            this.label2.AutoSize = true;
            this.label2.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.label2.Location = new Point(15, 40);
            this.label2.Name = "label2";
            this.label2.Size = new Size(134, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Обычный метод:";

            this.btn1990.Location = new Point(15, 70);
            this.btn1990.Name = "btn1990";
            this.btn1990.Size = new Size(150, 30);
            this.btn1990.TabIndex = 2;
            this.btn1990.Text = "1990 год рождения";
            this.btn1990.UseVisualStyleBackColor = true;
            this.btn1990.Click += new EventHandler(this.btn1990_Click);

            this.btn2005.Location = new Point(180, 70);
            this.btn2005.Name = "btn2005";
            this.btn2005.Size = new Size(150, 30);
            this.btn2005.TabIndex = 3;
            this.btn2005.Text = "2005 год рождения";
            this.btn2005.UseVisualStyleBackColor = true;
            this.btn2005.Click += new EventHandler(this.btn2005_Click);

            this.lblResult.AutoSize = true;
            this.lblResult.Location = new Point(15, 110);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new Size(134, 13);
            this.lblResult.TabIndex = 4;
            this.lblResult.Text = "Результат обычного метода:";

            this.label3.AutoSize = true;
            this.label3.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.label3.Location = new Point(15, 140);
            this.label3.Name = "label3";
            this.label3.Size = new Size(173, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "Сокращенный метод:";

            this.btn1990Short.Location = new Point(15, 170);
            this.btn1990Short.Name = "btn1990Short";
            this.btn1990Short.Size = new Size(150, 30);
            this.btn1990Short.TabIndex = 6;
            this.btn1990Short.Text = "1990 год (сокращенно)";
            this.btn1990Short.UseVisualStyleBackColor = true;
            this.btn1990Short.Click += new EventHandler(this.btn1990Short_Click);

            this.btn2005Short.Location = new Point(180, 170);
            this.btn2005Short.Name = "btn2005Short";
            this.btn2005Short.Size = new Size(150, 30);
            this.btn2005Short.TabIndex = 7;
            this.btn2005Short.Text = "2005 год (сокращенно)";
            this.btn2005Short.UseVisualStyleBackColor = true;
            this.btn2005Short.Click += new EventHandler(this.btn2005Short_Click);

            this.lblShortResult.AutoSize = true;
            this.lblShortResult.Location = new Point(15, 210);
            this.lblShortResult.Name = "lblShortResult";
            this.lblShortResult.Size = new Size(153, 13);
            this.lblShortResult.TabIndex = 8;
            this.lblShortResult.Text = "Результат сокращенного метода:";

            this.btnClear.Location = new Point(15, 240);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(100, 30);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            this.label4.AutoSize = true;
            this.label4.Location = new Point(15, 280);
            this.label4.Name = "label4";
            this.label4.Size = new Size(157, 13);
            this.label4.TabIndex = 10;

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(354, 311);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblShortResult);
            this.Controls.Add(this.btn2005Short);
            this.Controls.Add(this.btn1990Short);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btn2005);
            this.Controls.Add(this.btn1990);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Калькулятор возраста";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}