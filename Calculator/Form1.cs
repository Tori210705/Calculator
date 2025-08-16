using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button17_Click(object sender, EventArgs e)
        {
            //click vao toan tu
            //click vao toan hang
            var btn = (Button)sender;
            if (btn.Text == "AC")
            {
                txtView.Text = "";
                txtResult.Text = "";
            }
            else
            if (Function.IsOperator(btn.Text))
            {
                //Neu la toan tu 
                if (txtView.Text == "")
                {
                    txtView.Text = ""; txtResult.Text = "";
                }
                else
                {
                    txtView.Text = txtView.Text + btn.Text;
                }
            }
            else if (btn.Text == "=")
            {
                var Result = Function.ConvertInfixToPostfix(txtView.Text);
                txtResult.Text = Function.CalculatorPostFix(Result).ToString();
            }
            else
            {
                //Neu la toan hang
                if (txtView.Text == "")
                {
                    txtView.Text = txtResult.Text + txtView.Text + btn.Text;
                    txtResult.Text = btn.Text;
                }
                else
                {
                    txtView.Text = txtView.Text + btn.Text;
                    txtResult.Text = btn.Text;
                }
            }
        }
    }
}
