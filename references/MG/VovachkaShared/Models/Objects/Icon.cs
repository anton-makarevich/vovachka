using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vovachka.Models.Objects
{
    public class QuestIcon:GameSpriteTouchable
    {
        public QuestIcon(string icon):base("Textures/Icons/"+icon)
        { }
    }
}
