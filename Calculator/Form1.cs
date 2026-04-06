using System;
using System.Windows.Forms;

namespace Calculator
{
    public class Form1 : Form
    {
        private TextBox display;
        private string currentInput = "";
        private string previousInput = "";
        private string operation = "";
        private bool operationPressed = false;

        public Form1()
        {
            this.Text = "Calculator";
            this.Size = new System.Drawing.Size(320, 480);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            display = new TextBox();
            display.Size = new System.Drawing.Size(280, 60);
            display.Location = new System.Drawing.Point(10, 10);
            display.Font = new System.Drawing.Font("Arial", 24);
            display.TextAlign = HorizontalAlignment.Right;
            display.ReadOnly = true;
            display.Text = "0";
            display.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            display.ForeColor = System.Drawing.Color.White;
            this.Controls.Add(display);

            string[,] buttons = {
                { "C", "+/-", "%", "÷" },
                { "7", "8", "9", "×" },
                { "4", "5", "6", "-" },
                { "1", "2", "3", "+" },
                { "0", ".", "⌫", "=" }
            };

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    string label = buttons[row, col];
                    Button btn = new Button();
                    btn.Text = label;
                    btn.Size = new System.Drawing.Size(65, 65);
                    btn.Location = new System.Drawing.Point(10 + col * 70, 90 + row * 70);
                    btn.Font = new System.Drawing.Font("Arial", 16);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.ForeColor = System.Drawing.Color.White;

                    if (label == "=")
                        btn.BackColor = System.Drawing.Color.FromArgb(255, 149, 0);
                    else if (label == "÷" || label == "×" || label == "-" || label == "+")
                        btn.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
                    else if (label == "C" || label == "+/-" || label == "%")
                        btn.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
                    else
                        btn.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);

                    btn.Click += (s, e) => ButtonClick(label);
                    this.Controls.Add(btn);
                }
            }
        }

        private void ButtonClick(string label)
        {
            switch (label)
            {
                case "C":
                    currentInput = "";
                    previousInput = "";
                    operation = "";
                    display.Text = "0";
                    break;

                case "+/-":
                    if (currentInput != "")
                    {
                        double val = double.Parse(currentInput) * -1;
                        currentInput = val.ToString();
                        display.Text = currentInput;
                    }
                    break;

                case "%":
                    if (currentInput != "")
                    {
                        double val = double.Parse(currentInput) / 100;
                        currentInput = val.ToString();
                        display.Text = currentInput;
                    }
                    break;

                case "÷":
                case "×":
                case "-":
                case "+":
                    previousInput = currentInput;
                    operation = label;
                    operationPressed = true;
                    break;

                case "⌫":
                    if (currentInput.Length > 0)
                    {
                        currentInput = currentInput.Substring(0, currentInput.Length - 1);
                        display.Text = currentInput == "" ? "0" : currentInput;
                    }
                    break;

                case "=":
                    if (previousInput != "" && currentInput != "")
                    {
                        double a = double.Parse(previousInput);
                        double b = double.Parse(currentInput);
                        double result = 0;

                        switch (operation)
                        {
                            case "+": result = a + b; break;
                            case "-": result = a - b; break;
                            case "×": result = a * b; break;
                            case "÷": result = b != 0 ? a / b : 0; break;
                        }

                        display.Text = result.ToString();
                        currentInput = result.ToString();
                        previousInput = "";
                        operation = "";
                    }
                    break;

                case ".":
                    if (!currentInput.Contains("."))
                    {
                        currentInput += ".";
                        display.Text = currentInput;
                    }
                    break;

                default:
                    if (operationPressed)
                    {
                        currentInput = "";
                        operationPressed = false;
                    }
                    currentInput += label;
                    display.Text = currentInput;
                    break;
            }
        }
    }
}