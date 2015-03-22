using DissApp.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input.Touch;
using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
        }

        public override void Update(RenderContext renderContext)
        {
            base.Update(renderContext);

        }

        public override void Activated()
        {
            base.Activated();
            AddHero();
        }

        public abstract void AddHero();
                                     
        #endregion
    }
}
