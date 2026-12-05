using DissApp.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using Vovachka.Models;

namespace Vovachka.Settings
{
    public class AppSettings
    {
        #region Constants
        
        const int _numOfRuns = 0;

        public const float PhotoMaxSize = 204f;
                
		#endregion

        #region Events
        public static event Action OnNotificationsChanged;
        public static event Action OnRegisterIdChanged;
        #endregion

        #region Fields
        static ISettingsContainer _localSettings;

        public static Random Rnd = new Random();
        static ObservableCollection<UserItem> _friends;

        static UserItem _currentUser=null;
        #endregion

        #region Properties
             
        public static int NumOfRuns
        {
            get
            {
                if (_localSettings.GetValue("NumOfRuns") == null)
                {
                    _localSettings.SetValue("NumOfRuns", _numOfRuns);
                    return _numOfRuns;
                }
                return Convert.ToInt32(_localSettings.GetValue("NumOfRuns"));
            }
            set
            {
                _localSettings.SetValue("NumOfRuns", value);

            }
        }

       
        public static UserItem CurrentUser
        {
            get
            {
                if (_currentUser == null)
                {
                    var id = _localSettings.GetValue("CurrentUser");
                    if (!string.IsNullOrEmpty(id))
                    {
                        _currentUser= Deserialize(id) as UserItem;
                    }
                }
                return _currentUser;
            }
            set
            {
                if (!value.Equals(_currentUser))
                {
                    _localSettings.SetValue("CurrentUser", Serialize(value));
                }
                _currentUser = value;
            }
        }

        #endregion

        #region Methods
        public static void Init(ISettingsContainer settingsContainer)
        {
            _localSettings = settingsContainer;
        }

        static void FriendsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            ViewModelProvider.NotifyPropertyChanged("Friends");
        }
        #endregion

        #region Json
        static string Serialize(object list)
        {
            return JsonConvert.SerializeObject(list, Formatting.Indented, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.All,
                TypeNameAssemblyFormat = FormatterAssemblyStyle.Simple
            });
        }

        static object Deserialize(string json)
        {
            return JsonConvert.DeserializeObject(json, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.All,
                TypeNameAssemblyFormat = FormatterAssemblyStyle.Simple
            });

        }

        #endregion
    }
}
