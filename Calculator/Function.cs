using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public class Function
    {
        public static bool IsOperator(string s)
        {
            switch (s)
            {
                case "+":
                case "-":
                case "*":
                case "/":
                    return true;
                default:
                    return false;
            }
        }
        //Xét độ ưu tiên của toán tử
        public static int ToanTu(char a)
        {
            switch (a)
            {
                case '+':
                case '-':
                    return 1;

                case '*':
                case '/':
                    return 2;

                case '(':
                case ')':
                    return 0;
            }
            return -1;
        }
        //Chuyển đổi Infix sang Postfix
        public static string ConvertInfixToPostfix(string infix)
        {
            string postfix = "";

            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < infix.Length; i++)
            {
                char ch = infix[i];

                if (char.IsDigit(ch))
                {
                    postfix += ch;
                }
                else if (ToanTu(ch) < 0)
                {
                    return "Phương trình không hợp lệ!";
                }
                else if (ch == '(')
                {
                    stack.Push(ch);
                }
                else if (ch == ')')
                {
                    while (stack.Count > 0 && stack.Peek() != '(')
                    {
                        postfix += stack.Pop();
                    }
                    stack.Pop();
                }
                else
                {
                    while (stack.Count > 0 && ToanTu(ch) <= ToanTu(stack.Peek()))
                    {
                        postfix += stack.Pop();
                    }
                    stack.Push(ch);
                }

            }
            while (stack.Count > 0)
            {
                postfix += stack.Pop();
            }

            return postfix;
        }
        //Tính toán Postfix
        public static double CalculatorPostFix(string postfix)
        {
            Stack<double> stack = new Stack<double>();
            for (int i = 0; i < postfix.Length; i++)
            {
                char ch = postfix[i];
                if (char.IsDigit(ch))
                {
                    stack.Push(ch - '0');
                }
                else
                {
                    double b = (double)stack.Pop();
                    double a = (double)stack.Pop();
                    double c = 0;
                    switch (ch)
                    {
                        case '+': c = a + b; break;
                        case '-': c = a - b; break;
                        case '*': c = a * b; break;
                        case '/': c = (double)a / b; break;
                    }
                    stack.Push(c);
                }
            }
            return (double)stack.Pop();
        }
    }

}
