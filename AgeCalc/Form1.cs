using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgeCalc
{
    public partial class Form1 : Form
    {
        
            public Form1()
            {
                InitializeComponent();
            }

            private void CalculateAge(int birthYear, int currentYear)
            {
                int age = currentYear - birthYear;
                lblResult.Text = $"Возраст: {age} лет";
            }

            private void CalculateAgeShort(int birthYear, int currentYear) =>
                lblShortResult.Text = $"Возраст: {currentYear - birthYear} лет";

            private void btn1990_Click(object sender, EventArgs e)
            {
                CalculateAge(1990, 2024);
            }

            private void btn2005_Click(object sender, EventArgs e)
            {
                CalculateAge(2005, 2024);
            }

            private void btn1990Short_Click(object sender, EventArgs e)
            {
                CalculateAgeShort(1990, 2024);
            }

            private void btn2005Short_Click(object sender, EventArgs e)
            {
                CalculateAgeShort(2005, 2024);
            }

            private void btnClear_Click(object sender, EventArgs e)
            {
                lblResult.Text = "Результат обычного метода:";
                lblShortResult.Text = "Результат сокращенного метода:";
            }
        }
    }