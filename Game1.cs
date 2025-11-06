using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace GameProject5
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private RubiksCube rubiksCube;
        private OrbitCamera camera;
        private KeyboardState previousKeyboard;
        private MouseState previousMouse;

        private Ray CalculateRay(Vector2 mousePosition, Matrix view, Matrix projection)
        {
            Viewport viewport = GraphicsDevice.Viewport;

            Vector3 nearPoint = viewport.Unproject(new Vector3(mousePosition, 0), projection, view, Matrix.Identity);

            Vector3 farPoint = viewport.Unproject(new Vector3(mousePosition, 1), projection, view, Matrix.Identity);

            Vector3 direction = Vector3.Normalize(farPoint - nearPoint);
            Ray r = new Ray(nearPoint, direction);

            return r;
        }

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = 1280;
            graphics.PreferredBackBufferHeight = 720;
            graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            rubiksCube = new RubiksCube(GraphicsDevice);
            camera = new OrbitCamera(GraphicsDevice, 10f);

            rubiksCube.Effect.View = camera.View;
            rubiksCube.Effect.Projection = camera.Projection;
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();
            MouseState mouseState = Mouse.GetState();

            if (keyboardState.IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            if (keyboardState.IsKeyDown(Keys.M) && previousKeyboard.IsKeyUp(Keys.M))
            {
                rubiksCube.IsLayerSelected = false;
                rubiksCube.Scramble();
            }

            camera.Update();

            if (rubiksCube.IsRotating == false)
            {
                if (mouseState.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released)
                {
                    Ray selection = CalculateRay(mouseState.Position.ToVector2(), camera.View, camera.Projection);
                    RubiksCube.HitInfo hit = rubiksCube.Intersect(selection);

                    if (hit.Hit == true)
                    {
                        rubiksCube.SelectLayer(hit.GridPos, hit.HitNormal);
                    }
                    else
                    {
                        rubiksCube.IsLayerSelected = false;
                    }
                }

                if (rubiksCube.IsLayerSelected == true)
                {
                    int direction = 0;

                    if ((keyboardState.IsKeyDown(Keys.Right) && previousKeyboard.IsKeyUp(Keys.Right)) || (keyboardState.IsKeyDown(Keys.D) && previousKeyboard.IsKeyUp(Keys.D)))
                    {
                        direction = 1;
                    }
                    else if ((keyboardState.IsKeyDown(Keys.Left) && previousKeyboard.IsKeyUp(Keys.Left)) || (keyboardState.IsKeyDown(Keys.A) && previousKeyboard.IsKeyUp(Keys.A)))
                    {
                        direction = -1;
                    }

                    if (direction != 0)
                    {
                        int adjustedDirection = rubiksCube.GetAdjustedDirection(direction, camera.Position);

                        rubiksCube.StartRotation(rubiksCube.SelectedAxis, rubiksCube.SelectedLayer, adjustedDirection);

                        rubiksCube.IsLayerSelected = false;
                    }
                }
            }
            rubiksCube.Update(gameTime);

            previousKeyboard = keyboardState;
            previousMouse = mouseState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.DarkGray);

            GraphicsDevice.RasterizerState = new RasterizerState() { CullMode = CullMode.None };

            rubiksCube.Effect.View = camera.View;
            rubiksCube.Effect.Projection = camera.Projection;

            rubiksCube.Draw(rubiksCube.Effect, rubiksCube.World);

            base.Draw(gameTime);
        }
    }
}
