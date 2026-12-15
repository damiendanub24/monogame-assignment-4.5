using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace monogame_assignment_4._5
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D snowTexture;

        Rectangle window;

        List<Rectangle> snowFlakes;

        Vector2 fallSpeed;

        Random generator;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            generator = new Random();
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            Rectangle tempSnowflake;
            fallSpeed = new Vector2(0, 2);
            snowTexture = Content.Load<Texture2D>("unnamed (10)");
            snowFlakes = new List<Rectangle>();
            for (int i = 0; i < 50; i++)
            {
                tempSnowflake = new Rectangle(
                generator.Next(window.Width),
                generator.Next(window.Height),
                8,
                8);
                snowFlakes.Add(tempSnowflake);
            }

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            for (int i = 0; i < snowFlakes.Count; i++)
            {
                snowFlakes[i] = new Rectangle(
                snowFlakes[i].X + (int)fallSpeed.X,
                snowFlakes[i].Y + (int)fallSpeed.Y,
                snowFlakes[i].Width,
                snowFlakes[i].Height);
                if (snowFlakes[i].Y > window.Height)
                {
                    snowFlakes[i] = new Rectangle(
                    generator.Next(window.Width),
                    generator.Next(-10, 0),
                    8,
                    8);
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();
            foreach (Rectangle snowFlake in snowFlakes)
                _spriteBatch.Draw(snowTexture, snowFlake, Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
