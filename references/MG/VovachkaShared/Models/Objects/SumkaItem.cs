using Sanet.Common;
using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vovachka.Scenes;

namespace Vovachka.Models.Objects
{
    public class SumkaItem:ItemLogic
    {
        public SumkaItem(QuestItem item) : base(item) { }

        public override void OnClick(QuestAction action)
        {
            switch (action)
            {
                case QuestAction.See:
                    UserCommunicator.ShowMessage("LabelItemSumkaSee".Localize());
                    break;
                case QuestAction.Take:
                    var scene = SceneManager.ActiveScene as LevelScene;
                    if (scene != null)
                    {
                        if (IsTaken)
                        {

                        }
                    }
                    break;
                    
            }
        }
    }
}
