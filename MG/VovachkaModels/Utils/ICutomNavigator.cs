using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vovachka.Models;

namespace Vovachka.Utils
{
    public interface ICustomNavigator
    {
        void NavigateToWebPage(string url);

        void RateApp();

        Task<string> AskForUser();

    }
}
