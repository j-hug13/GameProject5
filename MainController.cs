using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace GameProject5
{
    public enum GameState
    {
        Menu,
        Playing,
        Quit
    }

    public class MainController : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private GameState currentState = GameState.Menu;

        private MenuScreen menuScreen;
        private GameScene gameScene;

        public static int ScreenWidth = 1280; // 2560;
        public static int ScreenHeight = 720; //1440;

        public MainController()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = ScreenWidth;
            graphics.PreferredBackBufferHeight = ScreenHeight;
            graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            menuScreen = new MenuScreen();
            menuScreen.LoadContent(Content, this);

            gameScene = new GameScene(this, spriteBatch);
            gameScene.LoadContent(Content);
        }

        protected override void Update(GameTime gameTime)
        {
            switch (currentState)
            {
                case GameState.Menu:
                    GameState? state = menuScreen.Update(gameTime);
                    if (state != null)
                        currentState = state.Value;
                    break;

                case GameState.Playing:
                    gameScene.Update(gameTime);
                    break;

                case GameState.Quit:
                    Exit();
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            switch (currentState)
            {
                case GameState.Menu:
                    menuScreen.Draw(gameTime, spriteBatch, GraphicsDevice);
                    break;

                case GameState.Playing:
                    gameScene.Draw(gameTime, GraphicsDevice);
                    break;
            }

            base.Draw(gameTime);
        }
    }
}
