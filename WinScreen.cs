using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace GameProject5
{
    public class WinScreen
    {
        private SpriteFont spriteFont;
        private GraphicsDevice graphics;
        private Rectangle quitButtonBounds;

        private int width;
        private int height;

        private Color quitColor = Color.Red;

        public WinScreen(GraphicsDevice graphicsDevice, ContentManager content)
        {
            graphics = graphicsDevice;

            spriteFont = content.Load<SpriteFont>("bangers");

            width = graphics.Viewport.Width;
            height = graphics.Viewport.Height;

            quitButtonBounds = new Rectangle(width / 2 - 60, height - 90, 110, 60);
        }

        public bool CheckQuitBounds(MouseState currentMouse, MouseState previousMouse)
        {
            if (quitButtonBounds.Contains(currentMouse.Position))
            {
                quitColor = Color.MediumVioletRed;
            }
            if (!quitButtonBounds.Contains(currentMouse.Position))
            {
                quitColor = Color.Red;
            }

            if (currentMouse.LeftButton == ButtonState.Pressed && previousMouse.LeftButton == ButtonState.Released)
            {
                return quitButtonBounds.Contains(currentMouse.Position);
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch, string time)
        {
            Texture2D fadeTexture = new Texture2D(graphics, 1, 1);
            fadeTexture.SetData(new[] { Color.Black });
            spriteBatch.Draw(fadeTexture, graphics.Viewport.Bounds, Color.Black * 0.7f);

            string solvedText = "Congratulations!\n" + "You Solved the Cube!\n\n" + "Total " + time;

            Vector2 textSize = spriteFont.MeasureString(solvedText);
            Vector2 center = new Vector2(graphics.Viewport.Width / 2, graphics.Viewport.Height / 2);
            Vector2 textPosition = new Vector2((graphics.Viewport.Width / 2) - (textSize.X / 2), (graphics.Viewport.Height / 2) - (textSize.Y / 2));

            spriteBatch.DrawString(spriteFont, solvedText, center - textSize / 2 - new Vector2(0, 50), Color.White);

            textSize = spriteFont.MeasureString("QUIT");
            spriteBatch.DrawString(spriteFont, "QUIT", new Vector2(center.X - textSize.X / 2, graphics.Viewport.Height - 25 - textSize.Y), quitColor);
        }
    }
}
