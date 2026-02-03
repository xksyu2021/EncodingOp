using Microsoft.UI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using System;
using System.DirectoryServices.AccountManagement;


namespace EncodingOp
{
    public sealed partial class SelectPage : Page
    {
        public SelectPage()
        {
            InitializeComponent();
            string userName = UserPrincipal.Current.DisplayName;
            helloText.Text = "Hello " + userName;
        }

        public void Border_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new SolidColorBrush(Colors.Azure);
            }
        }
        public void Border_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new SolidColorBrush(Colors.GhostWhite);
            }
        }

        public void Border_Tapped(object sender, TappedRoutedEventArgs e)
        {
            var border = (Border)sender;
            if (border.Tag is string param)
            {
                Type? pageType = Type.GetType(param);
                if (pageType != null)
                {
                    Frame.Navigate(pageType);
                }
            }
        }
    }
}
