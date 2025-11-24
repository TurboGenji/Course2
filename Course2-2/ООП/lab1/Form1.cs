using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.textBox2.Text = string.Empty;
            string[] temp = this.textBox1.Text.Split('\n');
            Calculator calculator = new Calculator();
            try
            {
                foreach (string s in temp)
                {
                    this.textBox2.Text += calculator.ForKilogramLitr(s);
                    this.textBox2.Text += calculator.ResultingSumOfUses(s);
                }
            }
            catch (Exception ex)
            {
                this.textBox2.Text = ex.Message;
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

interface Operations
{
    string ForKilogramLitr(string line);
    string ResultingSumOfUses(string line);

}

class Calculator : Operations
{
    private void CheckForCompleteness(string line)
    {
        if (line.Split(' ').Length != 4) throw new Exception("Незавершенная строка");
        CheckForCorrectness(line);
    }
    private void CheckForCorrectness(string line)
    {
        try
        {
            System.Convert.ToDouble(line.Split(' ')[1]);
            System.Convert.ToDouble(line.Split(' ')[2]);
            System.Convert.ToDouble(line.Split(' ')[3]);
        }
        catch
        {
            throw new Exception("Неверный тип данных ввода");
        }
    }
    public string ForKilogramLitr(string line)
    {
        CheckForCompleteness(line);
        var s = line.Split(' ');
        double wholePrice = System.Convert.ToDouble(s[1]);
        double wholeTotal = System.Convert.ToDouble(s[2]);
        double forLitrKilo = Math.Round(wholePrice / wholeTotal, 2);
        return "Цена за единицу величины " + s[0] + ": " + forLitrKilo.ToString() + " | ";
    }
    public string ResultingSumOfUses(string line)
    {
        CheckForCompleteness(line);
        string resultingString = "";
        var s = line.Split(' ');
        resultingString += "Макс. использований " + s[0] + ": ";
        int uses = 0;
        try
        {
            uses = (int)(System.Convert.ToDouble(s[2]) / System.Convert.ToDouble(s[3]));
        }
        catch
        {
            throw new Exception("Нельзя делить на ноль");
        }
        if ((System.Convert.ToDouble(s[2]) % System.Convert.ToDouble(s[3])) != 0) uses++;
        resultingString += uses.ToString() + " | ";
        resultingString += "Общая сумма за данный товар в месяц: ";
        double Unfullness;
        int[] Months = { 31, 28, 31, 30, 31, 30, 31, 30, 31, 30, 31, 30 };
        if (uses >= Months[DateTime.Now.Month - 1])
            Unfullness = (double)Months[DateTime.Now.Month - 1] / (double)uses;
        else
        {
            resultingString += s[1] + " | ";
            return resultingString;
        }
        resultingString += Math.Round((System.Convert.ToDouble(s[1]) * Unfullness), 2).ToString() + " | ";
        return resultingString;
    }
}