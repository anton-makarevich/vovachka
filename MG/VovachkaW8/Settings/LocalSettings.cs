using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;


namespace Vovachka.Settings
{
    public class LocalSettings:ISettingsContainer
    {
        Windows.Storage.ApplicationDataContainer localSettings = Windows.Storage.ApplicationData.Current.LocalSettings;

        public string GetValue(string key)
        {
            if (!ContainsKey(key))
                return null;
            return localSettings.Values[key].ToString();
        }
        public void SetValue(string key, object value)
        {
            localSettings.Values[key] = value.ToString();
        }

        public bool ContainsKey(string key)
        {
            return localSettings.Values.ContainsKey(key);
        }
    }
   
}
