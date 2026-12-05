using DissApp.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input.Touch;
using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vovachka.Models;
using Vovachka.Models.Objects;

namespace Vovachka.Scenes
{
    public abstract class LevelScene : BaseScene
    {
        #region Constructor
        public LevelScene(string sceneName, ContentManager content)
            : base(sceneName,content) 
         {
             
         }
        #endregion

        #region Fields

        protected GameSprite _sceneSprite;
        
        #endregion

        #region Properties
        public QuestAction MainAction { get; set; }
        #endregion

        #region Methods

        public override void Initialize()
        {
            base.Initialize();
                        
            _viewModel = ViewModelProvider.GetViewModel<HomePageViewModel>();

            _sceneSprite= GetSceneObject2DByName<GameSprite>("BG");

            //load buttons
            foreach (var button in Buttons)
            {
                switch (button.Action)
                {
                    case "New":
                        button.OnClick += () => 
                        {
                            
                        };
                        break;
                    
                }
            }

            foreach (var button in ToggleButtons)
            {
                button.Switched += button_Switched;
            }
        }

        void button_Switched(object sender, EventArgs e)
        {
            GameToggleButton but = sender as GameToggleButton;
            if (but.IsChecked)
            {
                switch (but.Action)
                {
                    case "Voka":
                        MainAction = QuestAction.See;
                        break;
                    case "Ruka":
                        MainAction = QuestAction.Take;
                        break;
                    case "Naga":
                        MainAction = QuestAction.Walk;
                        break;
                }
                foreach (var button in ToggleButtons)
                {
                    if (button != but)
                        button.IsChecked = false;
                }
            }
        }

        public override void Update(RenderContext renderContext)
        {
            base.Update(renderContext);

        }

        public override void Activated()
        {
            base.Activated();
            LoadItems();
            AddHero();
        }

        public abstract void AddHero();

        public virtual void LoadItems() 
        {
            var items = SharedObjects.Items.Where(f => f.SceneName == this.SceneName);
            if (items!=null)
            {
                foreach (var item in items)
                {
                    if (string.IsNullOrEmpty(item.Location))
                    {
                        AddSceneObject(item);
                    }
                    else
                    {
                        var el = GetSceneObject2DByName<GameSprite>(item.Location);
                        if (el != null)
                            el.AddChild(item);
                    }
                }
            }
        }
                                     
        public virtual void TakeItem(QuestItem item)
        {

        }
        #endregion
    }
}
