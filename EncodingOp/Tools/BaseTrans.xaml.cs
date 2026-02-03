using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Runtime.Intrinsics.Arm;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EncodingOp.Tools
{
    public sealed partial class BaseTrans : Page
    {
        public BaseTrans()
        {
            InitializeComponent();
        }
        private void Exchange(object sender, RoutedEventArgs e)
        {
            string temp = From.Text;
            From.Text = To.Text;
            To.Text = temp;
        }
        private bool InputCheck(string input)
        {
            int from = int.Parse(From.Text);
            int to = int.Parse(To.Text);

            if (from < 2 || from > 36) return false;
            if (to < 2 || to > 36) return false;

            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string realChars = chars.Substring(0,from);

            for(int i = 0;i<input.Length;i++)
            {
                if(realChars.IndexOf(char.ToUpper(input[i]))<0) return false;
            }

            return true;
        }
        private void Op(object sender, RoutedEventArgs e)
        {
            string number = Input.Text;
            int fromBase = int.Parse(From.Text);
            int toBase = int.Parse(To.Text);

            char[] delimiters = { ' ', ',', ';' };
            string[] parts = number.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            string output = "";

            for(int i=0;i<parts.Length;i++)
            {
                string temp = parts[i];

                if (!InputCheck(temp)) return;
                const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                int decimalValue = 0;
                for (int j = 0; j < temp.Length; j++)
                {
                    int digit = chars.IndexOf(char.ToUpper(temp[j]));
                    decimalValue = decimalValue * fromBase + digit;
                }
                string result = "";
                do
                {
                    result = chars[decimalValue % toBase] + result;
                    decimalValue /= toBase;
                } while (decimalValue > 0);

                output += result;
                output += " ";
            }

            output = output.Remove(output.Length - 1);
            Output.Text = output;

        }
    }
}
