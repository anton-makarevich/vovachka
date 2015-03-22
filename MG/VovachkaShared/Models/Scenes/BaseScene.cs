using DissApp.ViewModels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Sanet.XNAEngine;
using Sanet.XNAEngine.Animations;
using Sanet.XNAEngine.Sounds;
using System;
using System.Linq;
using System.Xml.Linq;

namespace Vovachka.Scenes
{
    public class BaseScene : GameScene
    {
        #region Fields
        GameSprite _waitIndicator;
        GameSprite _waitFadeOut;
        BGPanel _waitPanel;
        GameSprite _waitContainer;
        TextPrinter _waitText;

        GameButton btnSettings;

        protected HomePageViewModel _viewModel;
        #endregion

        public BaseScene(string sceneName, ContentManager content)
            : base(sceneName, content) 
        {
            _waitContainer = new GameSprite("WhitePixel");
            _waitContainer.Translate(-1,-1);
            _waitContainer.DrawInFrontOf3D = true;
            _waitContainer.Z = 100000;

            _waitFadeOut = new GameSprite("WhitePixel");
            _waitFadeOut.Color = new Microsoft.Xna.Framework.Color(0.25f*Vector4.One);
            _waitFadeOut.Translate(1, 1);
            _waitFadeOut.Scale(SceneManager.RenderContext.ViewSize);
            _waitContainer.AddChild(_waitFadeOut);

            _waitPanel = new BGPanel("Textures/Panel/corner", "Textures/Panel/main", "Textures/Panel/side", "Textures/Panel/top", 280, 280);
            _waitPanel.Color = Color.WhiteSmoke;
            _waitContainer.AddChild(_waitPanel);

            _waitIndicator= new GameSprite("Animations/loading");
            _waitIndicator.FrameAnimation = new FrameAnimation(XElement.Parse(@"<Animation
              Type=""FrameAnimation""
              FrameInterval=""105""
              Frames=""8""
              FramesOrder=""0,1,2,3,4,5,6,7""
              IsLooping=""true""
              FramesInRow=""2""
              AutoPlay=""true""
              PlayOnClick=""false""
              />"));
            _waitContainer.AddChild(_waitIndicator);

            _waitText = new TextPrinter("Fonts/textfont");
            //_waitText.Tag = "PleaseWaitLabel";
            _waitText.FontScale = 0.7f;
            _waitText.TextColor = Color.DarkGray;
            _waitText.Alignment = TextAlignment.Middle;
            Texts.Add(_waitText);
            //_waitContainer.AddChild(_waitText);
            
            AddSceneObject(_waitContainer);
            _waitContainer.CanDraw = false;
        }

        public override bool IsBusy
        {
            get
            {
                return _waitContainer.CanDraw;
            }
            set
            {
                _waitContainer.CanDraw = value;
                if (value)
                    _waitIndicator.FrameAnimation.PlayAnimation();
                else
                    _waitIndicator.FrameAnimation.StopAnimation();
            }
        }

        public override void Activated()
        {
            base.Activated();
            
            foreach (var text in Texts)
            {
                if (!string.IsNullOrEmpty(text.Tag))
                    text.Text = text.Tag.Localize();
            }

            /*foreach (var text in TextFields)
            {
                if (!string.IsNullOrEmpty(text.TipTextLabel))
                    text.TipText = text.TipTextLabel.Localize();
            }

            var _song = SceneData.Descendants("Scene").FirstOrDefault().Attribute("Song").Value;
            if (!string.IsNullOrEmpty(_song))
                SoundsProvider.PlaySong(_song);
            //SoundsProvider.PlaySound("ui_page_turn");*/
        }

        public override void LoadContent(Microsoft.Xna.Framework.Content.ContentManager contentManager)
        {
            base.LoadContent(contentManager);
            var pos=(SceneManager.RenderContext.ViewSize - new Vector2(_waitPanel.Width,_waitPanel.Height))*0.5f;
            _waitIndicator.Translate(pos+Vector2.One*100);
            _waitPanel.Translate(pos);
            _waitText.Rect = new Rectangle((int)pos.X+10, (int)pos.Y + 180, 300, 130);

            btnSettings = Buttons.FirstOrDefault(f => f.Action == "Settings");
            if (btnSettings!=null)
            {
                btnSettings.OnClick += () => SceneManager.SetActiveScene("Settings");
            }
            
        }
    }
}
