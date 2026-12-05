using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vovachka.Settings;
using System.Collections.ObjectModel;
using Vovachka.Models;
using Vovachka.Utils;

namespace DissApp.ViewModels
{
    public class HomePageViewModel:BaseViewModel
    {
        #region Constructor
        public HomePageViewModel()
        {
            
        }
        #endregion

        #region Fields
        #endregion

        #region Properties
        public UserItem User
        {
            get
            { return AppSettings.CurrentUser; }
            set
            {
                AppSettings.CurrentUser = value;
                NotifyPropertyChanged();
            }
        }
        #endregion

        #region Methods
        public async void Load()
        {
            ViewModelProvider.IsBusy = true;

            if (User == null)
            {
                //we are not logged in
                await NavigationContext.AskForUser();
            }

            ViewModelProvider.IsBusy = false;

            ViewModelProvider.NotifyPropertyChanged("User");

            
        }

        
        #endregion
    }
}
