using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace EncodingOp 
{ 
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.Resize(new Windows.Graphics.SizeInt32(900, 1000));

            this.AppWindow.Changed += (sender, args) =>
            {
                if (args.DidSizeChange &&
                    (sender.Size.Width < 900 || sender.Size.Height < 1000))
                {
                    sender.Resize(new Windows.Graphics.SizeInt32(900, 1000));
                }
            };
        }
        public void AppTitleBar_BackRequested(TitleBar sender, object args)
        {
            if (rootFrame.CanGoBack == true)
            {
                rootFrame.GoBack();
            }
        }
    }
}
