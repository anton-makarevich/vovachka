using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vovachka.Models.Objects
{
    public static class SharedObjects
    {
        static List<QuestItem> _items;

        public static QuestHero MainHero { get; set; }

        public static List<QuestItem> Items
        {
            get
            { return _items; }
        }

        public static void LoadItems()
        {
            _items = new List<QuestItem>();
            var itemsData = XMLLoader.LoadDocument("Data/Items/Items.xml");
            var itemsList=itemsData.Descendants("Item").ToList();
            if (itemsList != null)
            {
                foreach (var data in itemsList)
                {
                    var item = new QuestItem(data);
                    item.DrawInFrontOf3D = false;
                    _items.Add(item);
                }

            }
        }

        public static void Load(ContentManager content)
        {
            foreach (var item in Items)
                item.LoadContent(content, false);
        }

    }
}
