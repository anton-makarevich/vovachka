using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.System;
using System.Threading;
using Vovachka.Models;

namespace Vovachka.Utils
{
    public class CustomNavigator:ICustomNavigator
    {
        #region Events
        public event Action NameRequest;
        #endregion

        #region Methods
        public async void NavigateToWebPage(string url)
        {
            await Launcher.LaunchUriAsync(new Uri(url));
        }

        public async void RateApp()
        {
            await Launcher.LaunchUriAsync(new Uri("ms-windows-store:REVIEW?PFN=PFN here"));
        }

        public async Task<string> AskForUser()
        {
            var tcs = new TaskCompletionSource<string>();

            if (NameRequest != null)
            {
                Action<string> handler = null;
                handler = (result) =>
                {
                    //we got result and can return it 
                    PlatformActions.GotName -= handler;
                    tcs.SetResult(result);
                };
                PlatformActions.GotName += handler;
                NameRequest();//launch the page
            }
            else
                return null;

            return await tcs.Task;
        }

        #endregion
    }
}