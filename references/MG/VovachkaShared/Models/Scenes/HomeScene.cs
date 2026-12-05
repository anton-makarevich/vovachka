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
using Vovachka.Settings;

namespace Vovachka.Scenes
{
    public class HomeScene : BaseScene
    {
        #region Constructor
        public HomeScene(string sceneName, ContentManager content)
            : base(sceneName,content) 
         {
             
         }
        #endregion

        #region Fields
        GameButton _newButton;
        GameButton _contButton;

        #endregion

        #region Methods

        public override void Initialize()
        {
            base.Initialize();
                        
            _viewModel = ViewModelProvider.GetViewModel<HomePageViewModel>();

            

            //load buttons
            foreach (var button in Buttons)
            {
                switch (button.Action)
                {
                    case "New":
                        _newButton = button;
                        _newButton.OnClick += () => 
                        {
                            SceneManager.SetActiveScene("Level11");
                        };
                        break;
                    
                }
            }
        }

        
        public override void LoadContent(ContentManager contentManager)
        {
            base.LoadContent(contentManager);
            _viewModel.PropertyChanged += _viewModel_PropertyChanged;
            _viewModel.Load();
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
                case "User":
                    if (AppSettings.CurrentUser != null && SharedObjects.MainHero==null)
                    {
                        SharedObjects.MainHero = new QuestHero(AppSettings.CurrentUser);
                        SharedObjects.MainHero.Initialize();
                        SharedObjects.MainHero.LoadContent(SceneManager.RenderContext.GlobalContentManager, false);
                    }
                    break;
            }
        }
       
                              
        #endregion
    }
}
