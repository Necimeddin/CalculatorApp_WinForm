using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        string firstNumber = "";
        string secondNumber = "";
        string operation = "";
        bool writingSecond = false;
        public Form1()
        {
            InitializeComponent();
        }
        private void Number(string number)
        {
            if (!writingSecond)
            {
                firstNumber += number;
                txt_box_result.Text = firstNumber + " " + operation;
            }
            else
            {
                secondNumber += number;
                txt_box_result.Text = firstNumber + " " + operation + " " + secondNumber;
            }
        }
        private void SetOperation(string op)
        {
            if (firstNumber == "") return;
            operation = op;
            writingSecond = true;
            txt_box_result.Text = firstNumber + " " + operation;
        }

        private void btn_1_Click(object sender, EventArgs e)
        {
            Number("1");
        }

        private void btn_2_Click(object sender, EventArgs e)
        {
            Number("2");
        }

        private void btn_3_Click(object sender, EventArgs e)
        {
            Number("3");
        }

        private void btn_4_Click(object sender, EventArgs e)
        {
            Number("4");
        }

        private void btn_5_Click(object sender, EventArgs e)
        {
            Number("5");
        }

        private void btn_6_Click(object sender, EventArgs e)
        {
            Number("6");
        }

        private void btn_7_Click(object sender, EventArgs e)
        {
            Number("7");
        }

        private void btn_8_Click(object sender, EventArgs e)
        {
            Number("8");
        }

        private void btn_9_Click(object sender, EventArgs e)
        {
            Number("9");
        }

        private void btn_0_Click(object sender, EventArgs e)
        {
            Number("0");
        }

        private void btn_div_Click(object sender, EventArgs e)
        {
            SetOperation("/");
        }

        private void btn_multi_Click(object sender, EventArgs e)
        {
            SetOperation("*");
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            SetOperation("+");
        }

        private void btn_sub_Click(object sender, EventArgs e)
        {
            SetOperation("-");
        }

        private void btn_equal_Click(object sender, EventArgs e)
        {
            if (firstNumber == "" || secondNumber == "" || operation == "") return;
            double a = double.Parse(firstNumber);
            double b = double.Parse(secondNumber);
            double result = 0;
            switch (operation)
            {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/": result = b != 0 ? a / b : 0; break;
            }
            txt_box_result.Text = result.ToString();
            firstNumber = result.ToString();
            secondNumber = "";
            operation = "";
            writingSecond = false;
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            firstNumber = "";
            secondNumber = "";
            operation = "";
            writingSecond = false;
            txt_box_result.Text = "";
        }

        private void btn_dot_Click(object sender, EventArgs e)
        {
            if (!writingSecond)
            {
                if (!firstNumber.Contains("."))
                {
                    if (firstNumber == "") firstNumber = "0.";
                    else firstNumber += ".";
                    txt_box_result.Text = firstNumber + " " + operation;
                }
            }
            else
            {
                if (!secondNumber.Contains("."))
                {
                    if (secondNumber == "") secondNumber = "0.";
                    else secondNumber += ".";
                    txt_box_result.Text = firstNumber + " " + operation + " " + secondNumber;
                }
            }
        }
    }
}