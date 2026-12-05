using Vovachka.Settings;
using DissApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vovachka.API;
using Vovachka.Models;

namespace Vovachka.Utils
{
    public static class NavigationContext
    {
        #region Fields
        static ICustomNavigator _navigator;
        #endregion

        #region Properties
        
        #endregion

        #region Methods
        public static void Initialize(ICustomNavigator navigator)
        {
            _navigator = navigator;
        }

        public static void RateApp()
        {
            _navigator.RateApp();
        }

        public static void NavigateToWebPage(string url)
        {
            _navigator.NavigateToWebPage(url);
        }

        public static async Task AskForUser()
        {
            bool done = false;

            UserItem user = new UserItem();

            user.Id = await _navigator.AskForUser();

            var oldUser = await ApiCommunicator.GetUserById(user.Id);

            done = true;

            if (oldUser == null)
            {
                await ApiCommunicator.InsertUser(user);
            }
             
           AppSettings.CurrentUser = user;
            
        }

        #endregion
    }
}
