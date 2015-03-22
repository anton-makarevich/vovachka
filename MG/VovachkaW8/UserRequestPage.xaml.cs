using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Windows.System;
using Sanet.XNAEngine;
using Vovachka.Utils;

// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkID=390556

namespace VovachkaW8
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class UserRequestPage : Page
    {
        public UserRequestPage()
        {
            this.InitializeComponent();
            
        }

        #region Methods
        /// <summary>
        /// Invoked when this page is about to be displayed in a Frame.
        /// </summary>
        /// <param name="e">Event data that describes how this page was reached.
        /// This parameter is typically used to configure the page.</param>
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            Refresh();
        }

        public void Refresh()
        {
            Title.Text = "LabelEnterUsername".Localize();
            Username.PlaceholderText = "LabelUsername".Localize();
            OkButton.Content = "LabelOk".Localize();
            
                       
        }
             
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Don't dismiss dialog.
            if (!string.IsNullOrEmpty(Username.Text))
            {
                PlatformActions.SetUserRequestResult(Username.Text);
            }
            else
            {
                Hint.Text = "LabelAddFriendErrorMessage".Localize();
                return;
            }
        }

        private void txt_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key.Equals(VirtualKey.Enter))
            {
                switch (int.Parse((sender as TextBox).Tag.ToString()))
                {
                    case 1:
                        OkButton_Click(null, null);
                        break;
                }
            }
        }
        #endregion
    }
}
