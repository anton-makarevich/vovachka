using Microsoft.WindowsAzure.MobileServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vovachka.Models;
using Vovachka.Settings;

namespace Vovachka.API
{
    public static class ApiCommunicator
    {
        #region Fields
        // This MobileServiceClient has been configured to communicate with your local
        // test project for debugging purposes.
        //public static MobileServiceClient MobileService = new MobileServiceClient("http://localhost:50002");

        // This MobileServiceClient has been configured to communicate with your Mobile Service's url
        // and application key. You're all set to start working with your Mobile Service!
        static MobileServiceClient _mobileService;

        private static IMobileServiceTable<UserItem> _usersTable;
        #endregion

        #region Properties
        static MobileServiceClient MobileService
        {
            get
            {
                if (_mobileService == null)
                    _mobileService = new MobileServiceClient("https://vov.azure-mobile.net/", "dvvCdprIifbFOQkyQyXUNyLiePXdln82");
                return _mobileService;
            }
        }

        public static IMobileServiceTable<UserItem> UsersTable
        {
            get
            {
                if (_usersTable==null)
                    _usersTable=MobileService.GetTable<UserItem>();
                return _usersTable;
            }
        }

        
        #endregion

        #region Methods
        #region Users
        public static async Task<UserItem> GetUserById(string id)
        {
            try
            {
                var rv = await UsersTable.LookupAsync(id);
                return rv;
            }
            catch (Exception ex)
            {
                Debug.WriteLine( ex.Message);
                return null;
            }
        }

        public static async Task<List<UserItem>> GetAllUsers()
        {
            var rv = await UsersTable.ToListAsync();
            return rv;
        }

        public static async Task InsertUser(UserItem user)
        {
            await UsersTable.InsertAsync(user);
        }

        public static async void UpdateUser(UserItem user)
        {
            //ViewModelProvider.IsBusy = true;
            try
            {
                await UsersTable.UpdateAsync(user);
                AppSettings.CurrentUser = user;
            }
            finally
            {
                //ViewModelProvider.IsBusy = false;
            }
        }

        
        #endregion

       
        #endregion
    }
}
