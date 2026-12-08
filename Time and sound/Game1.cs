using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Time_and_sound
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        SpriteFont bombFont;
        Texture2D bombTexture, pliersTexture, explosionTexture;
        Rectangle bombRect, pliersRect;

        SoundEffect explosion;
        SoundEffectInstance exposionInstance;

        Rectangle window;
        Rectangle restRect, explosionRect;

        float seconds;
        bool exploded;

        MouseState mouseState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            bombRect = new Rectangle(50, 50, 700, 400);
            restRect = new Rectangle(253, 132, 10, 17);

            pliersRect = new Rectangle(580, 300, 700, 400 );
            explosionRect = new Rectangle(window.Width * 2, window.Height * 2, 700, 400);

            seconds = 10;
            exploded = false;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            bombTexture = Content.Load<Texture2D>("bomb");
            bombFont = Content.Load<SpriteFont>("BombFont");
            explosion = Content.Load<SoundEffect>("explosion");
            exposionInstance = explosion.CreateInstance();
            pliersTexture = Content.Load<Texture2D>("pliers");
            explosionTexture = Content.Load<Texture2D>("explosiontext");
        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();

            //this.Window.Title = mouseState.Position.ToString();

            seconds -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            if(mouseState.LeftButton == ButtonState.Pressed && restRect.Contains(mouseState.Position))
            {
                seconds = 10;
            }

            if (mouseState.LeftButton == ButtonState.Pressed && pliersRect.Contains(mouseState.Position))
            {
               
                    pliersRect.X = mouseState.Position.X;
                    pliersRect.Y = mouseState.Position.Y;
                
            }

            if ( seconds <= 0 && !exploded)
            {
                seconds = 10;
                exposionInstance.Play();
                exploded = true;
            }

            if(exploded == true)
            {
                explosionRect = new Rectangle(50, 50, 700, 400);
            }

            if(exposionInstance.State == SoundState.Stopped && exploded)
            {
                Exit();
            }

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            _spriteBatch.Draw(bombTexture,bombRect, Color.White);
            _spriteBatch.DrawString(bombFont, seconds.ToString("0:00"), new Vector2(270, 200), Color.Black);
            _spriteBatch.Draw(pliersTexture, pliersRect, Color.White);
            _spriteBatch.Draw(explosionTexture, explosionRect, Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
