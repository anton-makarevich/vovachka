using DissApp.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input.Touch;
using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vovachka.Models.Objects;

namespace Vovachka.Scenes
{
    public class Level11Scene : LevelScene
    {
        #region Constructor
        public Level11Scene(string sceneName, ContentManager content)
            : base(sceneName,content) 
         {
             
         }
        #endregion

        #region Fields
        GameSpriteTouchable _floor;
        #endregion

        #region Methods

        public override void Initialize()
        {
            base.Initialize();
                        
            _viewModel = ViewModelProvider.GetViewModel<HomePageViewModel>();

            _floor = _sceneSprite.GetChildByName<GameSpriteTouchable>("Floor");
            _floor.OnClick += _floor_OnClick;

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

        void _floor_OnClick()
        {
            SharedObjects.MainHero.MoveTo(_floor.Touch.PressPointPrevious/*-_floor.WorldPosition*/);
        }

        
        public override void LoadContent(ContentManager contentManager)
        {
            base.LoadContent(contentManager);
        }

        public override void Update(RenderContext renderContext)
        {
            
            base.Update(renderContext);

        }

        public override void Activated()
        {
            _viewModel.PropertyChanged -= _viewModel_PropertyChanged;
            _viewModel.PropertyChanged += _viewModel_PropertyChanged;

            base.Activated();
          
        }

        public override void Deactivated()
        {
            _viewModel.PropertyChanged -= _viewModel_PropertyChanged;
            base.Deactivated();
        }

        

        void _viewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "IsBusy":
                    IsBusy = _viewModel.IsBusy;
                    break;
                
            }
        }

        public override void AddHero()
        {
            _sceneSprite.AddChild(SharedObjects.MainHero);
            SharedObjects.MainHero.Stop();
            SharedObjects.MainHero.FootPos=new Vector2(300, 350);

        }
                              
        #endregion
    }
}
