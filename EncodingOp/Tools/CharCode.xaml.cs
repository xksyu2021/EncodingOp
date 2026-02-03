using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Text;

namespace EncodingOp.Tools
{
    public sealed partial class CharCode : Page
    {
        private bool isChToCode = true;

        public CharCode()
        {
            InitializeComponent();
        }

        private void Exchange(object sender, RoutedEventArgs e)
        {
            if (isChToCode)
            {
                Grid.SetColumn(CodeList, 1);
                Grid.SetColumn(Text, 3);
            }
            else
            {
                Grid.SetColumn(CodeList, 3);
                Grid.SetColumn(Text, 1);
            }
            isChToCode = !isChToCode;
            MyGrid.UpdateLayout();
        }

        private bool InputCheck(bool isHEX,string input)
        {
            if (isChToCode) return true;
            input.ToUpper();
            for(int i=0;i<input.Length;i++)
            {
                char temp = input[i];
                if (!(temp >= '0' && temp <= '9' || isHEX && temp >= 'A' && temp <= 'F' || temp==' '))
                {
                    return false;
                }
            }
            return true;
        }

        private string TransferBase_String_Basic(string numberString, int from, int to)
        {
            switch (to)
            {
                default:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper();
                case 2:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper().PadLeft(8, '0');
                case 8:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper().PadLeft(3, '0');
                case 16:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper().PadLeft(2, '0');
            }
        }

        private string TransferBase_String(string numberString, int from, int to)
        {
            switch (to) 
            {
                default:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper();
                case 2:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper().PadLeft(16, '0');
                case 8:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper().PadLeft(6, '0');
                case 16:
                    return Convert.ToString(Convert.ToInt32(numberString, from), to).ToUpper().PadLeft(4, '0');
            }
        }
        private string TransferBase_Byte(byte numberByte, int to)
        {
            switch (to)
            {
                default:
                    return Convert.ToString(numberByte, to).ToUpper();
                case 2:
                    return Convert.ToString(numberByte, to).ToUpper().PadLeft(8, '0');
                case 8:
                    return Convert.ToString(numberByte, to).ToUpper().PadLeft(3, '0');
                case 16:
                    return Convert.ToString(numberByte, to).ToUpper().PadLeft(2, '0');
            }
        }

        private void Op(object sender, RoutedEventArgs e)
        {
            string input = Input.Text;
            string temp = "";
            string output = "";
            int baseCode = 10;
            bool check = InputCheck(false, input);

            switch (NumberComboBox.SelectedIndex)
            {
                case 0:
                    {
                        baseCode = 2;
                        break;
                    }
                case 1:
                    {
                        baseCode = 8;
                        break;
                    }
                case 2:
                    {
                        baseCode = 10;
                        break;
                    }
                case 3:
                    {
                        baseCode = 16;
                        check = InputCheck(true, input);
                        break;
                    }
            }
            if (!check) return;

            if (isChToCode)
            {
                switch (EncodeComboBox.SelectedIndex)
                {
                    case 0:
                        {
                            for (int i = 0; i < input.Length; i++)
                            {
                                int charCode = (int)(input[i]);
                                if (charCode > 127) continue;
                                temp += TransferBase_String_Basic(charCode.ToString(), 10, baseCode);
                                temp += " ";
                            }
                            break;
                        }
                    case 1:
                        {
                            for (int i = 0; i < input.Length; i++)
                            {
                                int charCode = (int)(input[i]);
                                temp += TransferBase_String(charCode.ToString(), 10, baseCode);
                                temp += " ";
                            }
                            break;
                        }
                    case 2:
                        {
                            byte[] bytes = Encoding.UTF8.GetBytes(input);
                            for (int i = 0; i < bytes.Length; i++)
                            {
                                temp += TransferBase_Byte(bytes[i], baseCode);
                                temp += " ";
                            }
                            break;
                        }
                }

                if (temp.Length > 1)
                    output = temp.Remove(temp.Length - 1);
            }
            else
            {
                switch (EncodeComboBox.SelectedIndex)
                {
                    case 0:
                        {
                            char[] delimiters = { ' ', ',', ';' };
                            string[] parts = input.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                            for (int i = 0; i < parts.Length; i++)
                            {
                                string partDEC = TransferBase_String(parts[i], baseCode, 10);
                                if (int.Parse(partDEC) > 127) continue;
                                temp += (char)int.Parse(partDEC);
                            }
                            break;
                        }
                    case 1:
                        {
                            char[] delimiters = { ' ', ',', ';' };
                            string[] parts = input.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                            for (int i = 0; i < parts.Length; i++)
                            {
                                string partDEC = TransferBase_String(parts[i], baseCode, 10);
                                temp += (char)int.Parse(partDEC);
                            }
                            break;
                        }
                    case 2:
                        {
                            break;
                        }
                }
                output = temp;
            }
            
            Output.Text = output;
        }
    }
}
