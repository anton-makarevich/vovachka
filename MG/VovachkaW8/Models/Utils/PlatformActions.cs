using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Windows.Graphics.Imaging;
using Windows.Media.Capture;
using Windows.Media.MediaProperties;
using Windows.Storage;
using Windows.Storage.Streams;
using Windows.UI.Xaml.Media.Imaging;

namespace Vovachka.Utils
{
    /// <summary>
    /// Windows Phone 8 specific things
    /// </summary>
    public static class PlatformActions
    {
        #region Events
        public static event Action OnPhotoCapture;
        public static event Action OnBackNavigation;
        public static event Action<string> GotName;
        #endregion

        #region Methods
        
        #region Requests
        public static void SetUserRequestResult(string username)
        {
            if (GotName != null)
                GotName(username);
            NavigateBack();
        }

        
        #endregion

        public static void NavigateBack()
        {
            if (OnBackNavigation != null)
                OnBackNavigation();
        }
        #endregion
    }
}
