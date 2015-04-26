using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;
using Microsoft.Xna.Framework.Media;
using Sanet.XNAEngine;
using Sanet.XNAEngine.Sounds;
using Sanet.XNAEngine.Animations;
using System.Xml.Linq;
using Vovachka.Scenes;
using Vovachka.Models.Objects;

namespace Vovachka
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        GameSprite _loadingScreen = new GameSprite("Textures/ZAGR");
        GameSprite _loadingAnimation = new GameSprite("Animations/loading");

        string _aspectRatioMod = "169";

#if !NETFX_CORE
        public static ApplicationResources ResourceProvider = new ApplicationResources();
#endif
        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
			graphics.SupportedOrientations = DisplayOrientation.LandscapeLeft|DisplayOrientation.LandscapeRight;
            
            graphics.PreferMultiSampling = true;
            graphics.IsFullScreen = true;
            IsMouseVisible = true;

            // Frame rate is 30 fps by default for Windows Phone.
            TargetElapsedTime = TimeSpan.FromTicks(333333);

            // Extend battery life under lock.
            InactiveSleepTime = TimeSpan.FromSeconds(1);


        }

        public bool IsLoaded
        {
            get
            {
                return SceneManager.IsLoaded && SoundsProvider.IsLoaded && FontsProvider.IsLoaded;
            }
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            //init loading animation
            _loadingScreen.Initialize();
            _loadingAnimation.FrameAnimation = new FrameAnimation(XElement.Parse(@"<Animation
          Type=""FrameAnimation""
          FrameInterval=""15""
          Frames=""2""
          FramesOrder=""0,1,0""
          IsLooping=""true""
          FramesInRow=""2""
          AutoPlay=""false""
          PlayOnClick=""true""
          />"));
            _loadingAnimation.Initialize();
            _loadingAnimation.Translate(600, 500);
            _loadingAnimation.Scale(0.5f);

            SceneManager.RenderContext.GraphicsDevice = graphics.GraphicsDevice;
            SceneManager.RenderContext.GlobalContentManager = Content;

            //SceneManager.RenderContext.IsDebug = true;

            SceneManager.TranslationMode = SceneTranslationModes.None;

            LocalizerExtensions.Initialize(new string[] { "en", "ru", "by" });
            //force some localization, optional 
            //default system setting will be used if not specified
            LocalizerExtensions.CurrentLanguage = "ru";

            float ratio = (float)GraphicsDevice.Viewport.Height / (float)GraphicsDevice.Viewport.Width;

            if (ratio > 0.66)
            {
                _aspectRatioMod = "43";
                SceneManager.RenderContext.ViewSize = new Vector2(660, 495);
                _loadingAnimation.Translate(550, 500);
                
            }
            else
            {
                SceneManager.RenderContext.ViewSize = new Vector2(800, 480);
                _loadingScreen.Scale(1.46f, 1.2f);

            }
            SceneLoader.LoadScenes(_aspectRatioMod);
            SharedObjects.LoadItems();
            SceneManager.SetActiveScene("Home", SceneTranslationModes.None);

            
                        
            SceneManager.Initialize();
            
            base.Initialize();

            
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);
            SceneManager.RenderContext.SpriteBatch = spriteBatch;

#if ANDROID
            ((AndroidGameWindow)this.Window).SetResumer(new ResumeManager(this.Services,
            spriteBatch,
            "Textures/wait",
            1.0f, 0.01f));
#endif

            //loading splash animation
            _loadingAnimation.LoadContent(Content,false);
            _loadingScreen.LoadContent(Content,false);
            _loadingAnimation.FrameAnimation.PlayAnimation();
            //other loading in game loop

            SoundsProvider.IsMusicEnabled = true;

                        
            Sanet.XNAEngine.Extensions.LoadContent(Content);
            SharedObjects.Load(Content);
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// all content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (!IsLoaded)
            {
                
                //we are loading
                //update animation
                SceneManager.RenderContext.GameTime=gameTime;
                _loadingAnimation.Update(SceneManager.RenderContext);
                _loadingScreen.Update(SceneManager.RenderContext);
                //load content (one step)
                if (!SoundsProvider.IsLoaded)
                    SoundsProvider.LoadStep(Content);
                else if (!FontsProvider.IsLoaded)
                    FontsProvider.LoadStep(Content,false);
                else if(!SceneManager.IsLoaded)
                    SceneManager.LoadStep(Content);
                
            }
            else
            {
                // Allows the game to exit
                if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
                {
                    if (SceneManager.ActiveScene.SceneName == "Home")
                    {
#if ANDROID
                        Activity.MoveTaskToBack(true);
#elif WINDOWS_PHONE
                        SoundsProvider.IsMusicEnabled = false;
                        Exit();
#endif
                    }
                    else
                    {
                        do
                        {
                            SceneManager.NavigateBack();

                        }
                        while //Skip pages that can't be navigated, right now only completed level can't be navigated back
                            (!SceneManager.NewActiveScene.CanNavigateTo);


                    }

                }


                // TODO: Add your update logic here
                SceneManager.Update(gameTime);
            }
            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.FromNonPremultiplied(0,156,214,255));

            if (!IsLoaded)//render splash screen
            {
                SceneManager.RenderContext.GameTime=gameTime;
                SceneManager.RenderContext.SpriteBatch.Begin();
                _loadingScreen.Draw(SceneManager.RenderContext);
                _loadingAnimation.Draw(SceneManager.RenderContext);
                SceneManager.RenderContext.SpriteBatch.End();
            }
            else//render game
            SceneManager.Draw();

            base.Draw(gameTime);
        }
    }
}
