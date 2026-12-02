using AngouriMath.Extensions;
namespace upp3._1
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        #region Button Clicks
        private void square_Click(object sender, EventArgs e)
        {
            textBox.Text += "^2";
        }

        private void pi_Click(object sender, EventArgs e)
        {
            textBox.Text += "pi";
        }

        private void naturalnumber_Click(object sender, EventArgs e)
        {
            textBox.Text += "e";
        }

        private void clearEverything_Click(object sender, EventArgs e)
        {
            textBox.Clear();
        }

        private void backspace_Click(object sender, EventArgs e)
        {
            //textBox.Text = textBox.Text.Remove(textBox.Text.Length - 1, 1);
            textBox.Focus();
            SendKeys.Send("{BS}");

        }

        private void nthRoot_Click(object sender, EventArgs e)
        {
            textBox.Text += "root(x, y)";
        }

        private void oneOverX_Click(object sender, EventArgs e)
        {
            textBox.Text += "1/";
        }

        private void absolute_Click(object sender, EventArgs e)
        {
            textBox.Text += "abs(";
        }

        private void exp_Click(object sender, EventArgs e)
        {
            textBox.Text += ".e";
        }

        private void modolus_Click(object sender, EventArgs e)
        {
            textBox.Text += "mod(x, y)";
        }

        private void squareroot_Click(object sender, EventArgs e)
        {
            textBox.Text += "sqrt(";
        }

        private void openParenthesis_Click(object sender, EventArgs e)
        {
            textBox.Text += "(";
        }

        private void closeParenthesis_Click(object sender, EventArgs e)
        {
            textBox.Text += ")";
        }

        private void power_Click(object sender, EventArgs e)
        {
            textBox.Text += "^";
        }

        private void divide_Click(object sender, EventArgs e)
        {
            textBox.Text += "/";
        }

        private void factorial_Click(object sender, EventArgs e)
        {
            textBox.Text += "!";
        }

        private void seven_Click(object sender, EventArgs e)
        {
            textBox.Text += "7";
        }

        private void eight_Click(object sender, EventArgs e)
        {
            textBox.Text += "8";
        }

        private void nine_Click(object sender, EventArgs e)
        {
            textBox.Text += "9";
        }

        private void times_Click(object sender, EventArgs e)
        {
            textBox.Text += "*";
        }

        private void tenthpower_Click(object sender, EventArgs e)
        {
            textBox.Text += "10^";
        }

        private void four_Click(object sender, EventArgs e)
        {
            textBox.Text += "4";
        }

        private void five_Click(object sender, EventArgs e)
        {
            textBox.Text += "5";
        }

        private void six_Click(object sender, EventArgs e)
        {
            textBox.Text += "6";
        }

        private void minus_Click(object sender, EventArgs e)
        {
            textBox.Text += "-";
        }

        private void log_Click(object sender, EventArgs e)
        {
            textBox.Text += "log(";
        }

        private void one_Click(object sender, EventArgs e)
        {
            textBox.Text += "1";
        }

        private void two_Click(object sender, EventArgs e)
        {
            textBox.Text += "2";
        }

        private void three_Click(object sender, EventArgs e)
        {
            textBox.Text += "3";
        }

        private void plus_Click(object sender, EventArgs e)
        {
            textBox.Text += "+";
        }

        private void naturalLog_Click(object sender, EventArgs e)
        {
            textBox.Text += "ln";
        }

        private void plusminus_Click(object sender, EventArgs e)
        {
            textBox.Text = "-(" + textBox.Text + ")";
        }

        private void zero_Click(object sender, EventArgs e)
        {
            textBox.Text += "0";
        }

        private void comma_Click(object sender, EventArgs e)
        {
            textBox.Text += ".";
        }

        private void textBoxHistory_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            textBox.Text += textBoxHistory.SelectedText;
        }

        private void cos_Click(object sender, EventArgs e)
        {
            textBox.Text += "cos(";
        }

        private void tan_Click(object sender, EventArgs e)
        {
            textBox.Text += "tan(";
        }

        private void sin_Click(object sender, EventArgs e)
        {
            textBox.Text += "sin(";
        }
        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
                equals_Click(sender, e);
        }
        #endregion

        // Calculates what's in the textbox
        private void equals_Click(object sender, EventArgs e)
        {
            // Null calculations give unnecessary errors
            if (textBox.Text != "")
            {
                // Add textbox to the history segment
                textBoxHistory.AppendText(textBox.Text);
                textBoxHistory.AppendText(Environment.NewLine);

                // Special cases Angouri can't handle
                while (textBox.Text.Contains("root("))
                    textBox.Text = Calc(textBox.Text, "root(");
                while (textBox.Text.Contains("mod("))
                    textBox.Text = Calc(textBox.Text, "mod(");

                // The actual calculation part handled by angouris EvalNumerical
                try { textBox.Text = ((double)textBox.Text.EvalNumerical()).ToString(); }
                catch { textBox.Text = "Error"; }
            }
        }

        // Special case for functions not included in angouri
        // root(x, y) gets parsed into (x) ^ (1 / y)
        // eg. root(4, 2) => 4^(1/2), which angouri can handle
        // also includes mod parsing
        string Calc(string s, string function)
        {
            string x = "", y = "";
            bool beforeComma = true;
            int parenthesisCounter = 1, stepcounter = 1;
            char[] c = s.ToCharArray();

            for (int i = s.IndexOf(function) + function.Length; i < s.Length; i++)
            {
                if (c[i] == ',') beforeComma = false;
                else if (beforeComma)
                {
                    if (c[i] == '(') parenthesisCounter++;
                    else if (c[i] == ')') parenthesisCounter--;
                    if (parenthesisCounter == 0) break;
                    x += c[i];
                }
                else
                {
                    if (c[i] == '(') parenthesisCounter++;
                    else if (c[i] == ')') parenthesisCounter--;
                    if (parenthesisCounter == 0) break;
                    y += c[i];
                }
                stepcounter++;
            }
            string replacement;
            if (function == "root(") replacement = $"(({x})^(1/({y})))";
            // Calculate mod
            else if (function == "mod(") replacement = ((decimal)x.EvalNumerical() % (decimal)y.EvalNumerical()).ToString();
            else replacement = "invalid function";
            return s.Replace(s.Substring(s.IndexOf(function), function.Length + stepcounter), replacement);
        }
    }
}
