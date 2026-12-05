using DissApp.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input.Touch;
using Sanet.Common;
using Sanet.XNAEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vovachka.Models;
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
        GameSpriteTouchable _shafa;
        GameSpriteTouchable _shafaOpen;
        GameSpriteTouchable _shafaDoor1;
        #endregion

        #region Methods

        public override void Initialize()
        {
            base.Initialize();
                        
            _viewModel = ViewModelProvider.GetViewModel<HomePageViewModel>();

            _floor = _sceneSprite.GetChildByName<GameSpriteTouchable>("Floor");
            _floor.OnClick += _floor_OnClick;

            _shafa = _sceneSprite.GetChildByName<GameSpriteTouchable>("Shafa");
            _shafa.OnClick += _shafa_OnClick;

            _shafaDoor1 = _sceneSprite.GetChildByName<GameSpriteTouchable>("ShafaDoor1");
            _shafaDoor1.OnClick += _shafaDoor1_OnClick;

            _shafaOpen = _sceneSprite.GetChildByName<GameSpriteTouchable>("ShafaOpen");
            //_shafa.OnClick += _shafa_OnClick;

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

        void _shafaDoor1_OnClick()
        {
            switch (MainAction)
            {
                case QuestAction.See:
                    UserCommunicator.ShowMessage("LabelGameName".Localize(), "ItemShafaSee".Localize());
                    break;
                case QuestAction.Take:
                    CloseShafa();
                    //UserCommunicator.ShowMessage("LabelGameName".Localize(), "ItemFloorTake".Localize());
                    break;
            }
        }

        void _shafa_OnClick()
        {
            switch (MainAction)
            {
                case QuestAction.See:
                    UserCommunicator.ShowMessage("LabelGameName".Localize(), "ItemShafaSee".Localize());
                    break;
                case QuestAction.Take:
                    IsBusy = true;
                    SharedObjects.MainHero.MoveCompleted += OpenShafa;
                    SharedObjects.MainHero.MoveTo(new Vector2(315,260),false);
                    
                    break;
            }
        }

        void OpenShafa()
        {
            SharedObjects.MainHero.MoveCompleted -= OpenShafa;
            IsBusy = false;
            _shafa.CanDraw = false;
            _shafaOpen.CanDraw = true;
        }

        void CloseShafa()
        {
            _shafa.CanDraw =true;
            _shafaOpen.CanDraw = false;
        }

        void _floor_OnClick()
        {
            switch (MainAction)
            { 
                case QuestAction.Walk:
                    if (_shafaOpen.CanDraw)
                    {
                        UserCommunicator.ShowMessage("LabelGameName".Localize(), "LabelCloseShafa".Localize());
                        return;
                    }
                    SharedObjects.MainHero.MoveTo(_floor.Touch.PressPointPrevious);
                    break;
                case QuestAction.See:
                    UserCommunicator.ShowMessage("LabelGameName".Localize(), "ItemFloorSee".Localize());
                    break;
                case QuestAction.Take:
                    UserCommunicator.ShowMessage("LabelGameName".Localize(), "ItemFloorTake".Localize());
                    break;
            }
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
            SharedObjects.MainHero.DrawInFrontOf3D = true;
            SharedObjects.MainHero.Stop();
            SharedObjects.MainHero.FootPos=new Vector2(300, 350);

        }

        #endregion
    }
}
