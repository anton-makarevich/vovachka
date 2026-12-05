using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Vovachka.Scenes;

namespace Vovachka.Models.Objects
{
    public class QuestItem:GameObject2D
    {
        public QuestItem(XElement data)
        {
            Name = data.Attribute("Name").Value;
            Icon = data.Attribute("Icon").Value;
            Class = data.Attribute("Class").Value;
            SceneName = data.Attribute("Scene").Value;
            Location = data.Attribute("Location").Value;

            _icon = new QuestIcon(Icon);

            _icon.OnClick += OnClick;

            AddChild(_icon);

            Translate(data.Attribute("Position").Value);

            switch (Class)
            {
                case "Sumka":
                    _logic = new SumkaItem(this);
                    break;
            }
        }

        void OnClick()
        {
            _logic.OnClick(((LevelScene)Scene).MainAction);
        }

        #region Fields

        QuestIcon _icon;

        ItemLogic _logic;
#endregion

        #region Properties
        public string Name { get; private set; }

        public string Icon {get; private set;}

        public string Class { get; private set; }

        public string SceneName { get; private set; }

        public string Location { get; private set; }
        #endregion
    }
}
