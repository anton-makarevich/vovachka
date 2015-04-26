using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Popups;
using Sanet.XNAEngine;

namespace Sanet.Common
{
    public static class UserCommunicator
    {
        /// <summary>
        /// Asyncronius version of user notification - waits until user closes it
        /// </summary>
        /// <param name="title">notification title</param>
        /// <param name="message">notification message</param>
        /// <returns></returns>
        public async static Task<bool> ShowMessageAsync(string title, string message)
        {
            MessageDialog msg = new MessageDialog(message, title);
            msg.Commands.Add(new UICommand("Ok", new UICommandInvokedHandler((s) => { })));
            IUICommand x = await msg.ShowAsync();

            return true;

        }

        /// <summary>
        /// regular version of user notification, game continue while it's opened
        /// </summary>
        /// <param name="title">notification title</param>
        /// <param name="message">notification message</param>
        public async static void ShowMessage(string title, string message)
        {
            MessageDialog msg = new MessageDialog(message, title);
            msg.Commands.Add(new UICommand("Ok", new UICommandInvokedHandler((s) => { })));
            IUICommand x = await msg.ShowAsync();
            
        }
               
        public static void ShowMessage(string message)
        {
            ShowMessage("LabelGameName".Localize(), message);
        }
    }
}
