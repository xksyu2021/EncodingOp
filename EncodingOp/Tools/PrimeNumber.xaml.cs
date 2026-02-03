using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace EncodingOp.Tools
{
    public sealed partial class PrimeNumber : Page
    {
        private bool isSingle = false;
        private TextBox SingleInput;
        private StackPanel RangeInput;
        private TextBox Left, Right;

        public PrimeNumber()
        {
            InitializeComponent();
            RangeUI();
        }

        private void SingleUI()
        {
            MyGrid.Children.Remove(SingleInput);
            MyGrid.Children.Remove(RangeInput);
            SingleInput = new TextBox
            {
                Header = "输入",
                VerticalAlignment = VerticalAlignment.Top
            };
            Grid.SetRow(SingleInput, 1);
            Grid.SetColumn(SingleInput, 1);
            MyGrid.Children.Add(SingleInput);
        }
        private void RangeUI()
        {
            MyGrid.Children.Remove(SingleInput);
            MyGrid.Children.Remove(RangeInput);
            RangeInput = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Top,
                Spacing = 25
            };
            Grid.SetRow(RangeInput, 1);
            Grid.SetColumn(RangeInput, 1);

            Left = new TextBox
            {
                Header = "左边界",
            };
            Right = new TextBox
            {
                Header = "右边界",
            };

            RangeInput.Children.Add(Left);
            RangeInput.Children.Add(Right);
            MyGrid.Children.Add(RangeInput);
        }

        private void Single_Checked(object sender, RoutedEventArgs e)
        {
            isSingle = true;
            SingleUI();
        }

        private void Range_Checked(object sender, RoutedEventArgs e)
        {
            isSingle = false;
            RangeUI();
        }

        private bool InputCheck(string input)
        {
            for(int i=0;i<input.Length;i++)
            {
                if (input[i] > '9' || input[i] < '0') return false;
            }
            if (int.Parse(input) < 2) return false;
            return true;
        }

        private void Op(object sender, RoutedEventArgs e)
        {
            Output.Text = "";
            if (isSingle)
            {
                string input = SingleInput.Text;
                if (!InputCheck(input)) return;
                int num = int.Parse(input);
                if (checkPrime(num))
                    Output.Text = num + " 是质数";
                else
                    Output.Text = num + " 不是质数";
            }
            else 
            {
                string inputL = Left.Text;
                if (!InputCheck(inputL)) return;
                int left = int.Parse(inputL);
                string inputR = Right.Text;
                if (!InputCheck(inputR)) return;
                int right = int.Parse(inputR);
                if (left > right) return;

                for(int i=left;i<=right;i++)
                {
                    if (checkPrime(i)) Output.Text += (i + " ");
                }
            }
        }

        private bool checkPrime(int num)
        {
            if (num == 2) return true;
            for(int i=2;i<num;i++)
            {
                if (num % i == 0) return false;
            }
            return true;
        }
    }
}
