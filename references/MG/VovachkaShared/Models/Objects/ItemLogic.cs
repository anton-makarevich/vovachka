using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vovachka.Models.Objects
{
    public abstract class ItemLogic
    {
        protected QuestItem _item;

        public ItemLogic(QuestItem item)
        { _item = item; }

        public abstract void OnClick(QuestAction action);

        public bool IsTaken { get; set; }
    }
}
