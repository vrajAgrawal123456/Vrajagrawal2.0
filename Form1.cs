using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        private string currentInput = "";
        private string previousInput = "";
        private string operation = "";
        private bool operationPressed = false;

        public Form1()
        {
            InitializeComponent();
        }

        // =====================
        // NUMBER BUTTON CLICKS
        // =====================
        private void btnNumber_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (operationPressed)
            {
                txtDisplay.Text = "";
                operationPressed = false;
            }
            if (txtDisplay.Text == "0" && btn.Text != ".")
                txtDisplay.Text = btn.Text;
            else
                txtDisplay.Text += btn.Text;

            currentInput = txtDisplay.Text;
        }

        // =====================
        // OPERATION BUTTONS
        // =====================
        private void btnOperation_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (currentInput == "") return;

            previousInput = currentInput;
            operation = btn.Text;
            operationPressed = true;
            lblOperation.Text = previousInput + " " + operation;
        }

        // =====================
        // EQUALS BUTTON
        // =====================
        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (previousInput == "" || currentInput == "") return;

            double num1 = double.Parse(previousInput);
            double num2 = double.Parse(currentInput);
            double result = 0;

            try
            {
                switch (operation)
                {
                    case "+": result = num1 + num2; break;
                    case "-": result = num1 - num2; break;
                    case "×": result = num1 * num2; break;
                    case "÷":
                        if (num2 == 0)
                        {
                            txtDisplay.Text = "Error";
                            lblOperation.Text = "Cannot divide by 0";
                            currentInput = "";
                            previousInput = "";
                            return;
                        }
                        result = num1 / num2;
                        break;
                }

                lblOperation.Text = previousInput + " " + operation + " " + currentInput + " =";
                txtDisplay.Text = result.ToString("G");
                currentInput = result.ToString();
                previousInput = "";
                operation = "";
                operationPressed = true;
            }
            catch
            {
                txtDisplay.Text = "Error";
            }
        }

        // =====================
        // CLEAR BUTTON (C)
        // =====================
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            currentInput = "";
            previousInput = "";
            operation = "";
            lblOperation.Text = "";
            operationPressed = false;
        }

        // =====================
        // BACKSPACE BUTTON
        // =====================
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
                currentInput = txtDisplay.Text;
            }
            else
            {
                txtDisplay.Text = "0";
                currentInput = "";
            }
        }

        // =====================
        // PLUS/MINUS TOGGLE
        // =====================
        private void btnPlusMinus_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text != "0" && txtDisplay.Text != "")
            {
                if (txtDisplay.Text.StartsWith("-"))
                    txtDisplay.Text = txtDisplay.Text.Substring(1);
                else
                    txtDisplay.Text = "-" + txtDisplay.Text;
                currentInput = txtDisplay.Text;
            }
        }

        // =====================
        // PERCENT BUTTON
        // =====================
        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (currentInput != "")
            {
                double val = double.Parse(currentInput) / 100;
                txtDisplay.Text = val.ToString("G");
                currentInput = txtDisplay.Text;
            }
        }

        // =====================
        // KEYBOARD SUPPORT
        // =====================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.D0: case Keys.NumPad0: SimulateNumberClick("0"); break;
                case Keys.D1: case Keys.NumPad1: SimulateNumberClick("1"); break;
                case Keys.D2: case Keys.NumPad2: SimulateNumberClick("2"); break;
                case Keys.D3: case Keys.NumPad3: SimulateNumberClick("3"); break;
                case Keys.D4: case Keys.NumPad4: SimulateNumberClick("4"); break;
                case Keys.D5: case Keys.NumPad5: SimulateNumberClick("5"); break;
                case Keys.D6: case Keys.NumPad6: SimulateNumberClick("6"); break;
                case Keys.D7: case Keys.NumPad7: SimulateNumberClick("7"); break;
                case Keys.D8: case Keys.NumPad8: SimulateNumberClick("8"); break;
                case Keys.D9: case Keys.NumPad9: SimulateNumberClick("9"); break;
                case Keys.Decimal: case Keys.OemPeriod: SimulateNumberClick("."); break;
                case Keys.Add: SimulateOperationClick("+"); break;
                case Keys.Subtract: SimulateOperationClick("-"); break;
                case Keys.Multiply: SimulateOperationClick("×"); break;
                case Keys.Divide: SimulateOperationClick("÷"); break;
                case Keys.Enter: btnEquals_Click(null, null); break;
                case Keys.Escape: btnClear_Click(null, null); break;
                case Keys.Back: btnBackspace_Click(null, null); break;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
            return true;
        }

        private void SimulateNumberClick(string num)
        {
            if (operationPressed) { txtDisplay.Text = ""; operationPressed = false; }
            if (txtDisplay.Text == "0" && num != ".") txtDisplay.Text = num;
            else txtDisplay.Text += num;
            currentInput = txtDisplay.Text;
        }

        private void SimulateOperationClick(string op)
        {
            if (currentInput == "") return;
            previousInput = currentInput;
            operation = op;
            operationPressed = true;
            lblOperation.Text = previousInput + " " + op;
        }
    }
}
