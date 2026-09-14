using Faster_Game.screens;
using Microsoft.Xna.Framework.Content; 
using Microsoft.Xna.Framework.Graphics; 
using Microsoft.Xna.Framework.Input;
using System; 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace Faster_Game
{
    class Menu : iScreen // Menu class implementing the iScreen interface for screen management
    {
        private Texture2D texture; // Background texture for the menu
        private Texture2D startbutton; // Texture for the "Start" button
        private Texture2D loadbutton; // Texture for the "Load" button
        private Texture2D optionsbutton; // Texture for the "Options" button
        private Texture2D quitbutton; // Texture for the "Quit" button
        private Texture2D coinTexture; // Coin texture (spritesheet for animation)
        private Rectangle startButtonRect; // Rectangular area representing the clickable area for "Start"
        private Rectangle loadButtonRect; // Rectangular area for the "Load" button
        private Rectangle optionsButtonRect; // Rectangular area for the "Options" button
        private Rectangle quitButtonRect; // Rectangular area for the "Quit" button

        private readonly ScreenManager _screenManager; // Instance of ScreenManager to manage transitions
        private ContentManager _content; // ContentManager for loading assets like textures and music

        private Song background; // Background music for the menu
        private GraphicsDevice graphicsDevice;
        private Texture2D enemyTexture;
        private float fadeAlpha = 0f;
        private float blackScreenTimer = 0f;
        private bool startFadeIn = false;
        private iScreen previous;
        bool splashcreener = false;

        // Load the required content for the menu
        public void LoadContent(ContentManager content)
        {
            // Load background music for the menu
            background = content.Load<Song>("greenhill"); // Loads the "greenhill" song for background music
            MediaPlayer.IsRepeating = true; // Sets the music to loop
            MediaPlayer.Play(background); // Start playing the background music
        }

        // Constructor for initializing the menu with textures and setting up button areas
        public Menu(Texture2D _texture, Texture2D _startbutton, Texture2D _loadbutton, Texture2D _optionsbutton,
            Texture2D _quitbutton, ScreenManager screenManager, ContentManager content, Song _background, GraphicsDevice graphicsDevice, iScreen previous)
        {
            texture = _texture; // set the background texture
            startbutton = _startbutton; // set the texture for the "Start" button
            loadbutton = _loadbutton; // set the texture for the "Load" button
            optionsbutton = _optionsbutton; // set the texture for the "Options" button
            quitbutton = _quitbutton; // set the texture for the "Quit" button
            this.graphicsDevice = graphicsDevice;
            this.previous = previous;
            // Set up the button rectangles
            startButtonRect = new Rectangle(340, 30, 570, 125); // Position and size for the "Start" button
            loadButtonRect = new Rectangle(340, 190, 570, 125); // Position and size for the "Load" button
            optionsButtonRect = new Rectangle(340, 350, 570, 125); // Position and size for the "Options" button
            quitButtonRect = new Rectangle(340, 510, 570, 125); // Position and size for the "Quit" button

            _screenManager = screenManager; // Assign the screen manager instance
            _content = content; // set the content manager instance
            background = _background; // Set the background music
        }

        // Method for drawing the menu
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            if (blackScreenTimer < 2f && splashcreener == false)
            {
                // Draw a black screen
                spriteBatch.Draw(_screenManager.BlackTexture, new Rectangle(0, 0, 1280, 720), Color.Black);
            }

            else if (blackScreenTimer > 5 && splashcreener == false)
            {
                
                var origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
                spriteBatch.Draw(texture, new Vector2(1280 / 2f, 720 / 2f), null, Color.White, 0f, origin, 1f, SpriteEffects.None, 0f);
                //loads in the background image
                spriteBatch.Draw(startbutton, new Rectangle(340, -180, 700, 700), Color.White);
                spriteBatch.Draw(loadbutton, new Rectangle(340, -20, 700, 700), Color.White);
                spriteBatch.Draw(optionsbutton, new Rectangle(340, 140, 700, 700), Color.White);
                spriteBatch.Draw(quitbutton, new Rectangle(340, 300, 700, 700), Color.White);


            }
            

            spriteBatch.End();
        }



        // Update method for inputs in the menu
        public void Update(float delta)
        {
            if (blackScreenTimer < 5f) // Wait for 5 seconds
            {
                blackScreenTimer += delta;
            }
            else
            {
                startFadeIn = true;
            }

            // Fade in the menu after the black screen delay
            if (startFadeIn && fadeAlpha < 1f)
            {
                fadeAlpha += delta * 0.4f;
            }

            if (MediaPlayer.State != MediaState.Playing)
            {
                MediaPlayer.Play(background);
                MediaPlayer.IsRepeating = true;
            }

            MouseState mouseState = Mouse.GetState();

            if (mouseState.LeftButton == ButtonState.Pressed && startFadeIn)
            {
                // Check if the mouse clicked the "Start" button
                if (startButtonRect.Contains(mouseState.Position))
                {
                    // Handle starting the game
                    Texture2D backgroundTexture = _content.Load<Texture2D>("seamlesss"); // Load the level background
                    Texture2D idleTexture = _content.Load<Texture2D>("sonic/idle"); // Load idle animation
                    Texture2D runningTexture = _content.Load<Texture2D>("sonic/running"); // Load running animation
                    Texture2D jumpingTexture = _content.Load<Texture2D>("sonic/jumping"); // Load jumping animation
                    Texture2D walkingTexture = _content.Load<Texture2D>("sonic/walking"); // Load walking animation

                    Texture2D coinTexture = _content.Load<Texture2D>("coins"); // Load coins animation

                    Texture2D enemyTexture = new Texture2D(graphicsDevice, 1, 1);
                    enemyTexture.SetData(new[] { Color.Black });
                    _screenManager.ChangeScreen(new Level1(backgroundTexture, idleTexture, runningTexture,
                        jumpingTexture, walkingTexture, enemyTexture, graphicsDevice, coinTexture, _content, _screenManager)); 
                    // Change to Level1 screen with the loaded textures
                }

                // Check if the mouse clicked the "Load" button
                else if (loadButtonRect.Contains(mouseState.Position))
                {
                    // Handle starting the game
                    Texture2D preview1 = _content.Load<Texture2D>("preview1");
                    Texture2D preview2 = _content.Load<Texture2D>("preview2");
                    Texture2D preview3 = _content.Load<Texture2D>("volcano");
                    _screenManager.ChangeScreen(new loadmenu(preview1, preview2, preview3, graphicsDevice, _content, _screenManager));
                }
                // Check if the mouse clicked the "Options" button
                else if (optionsButtonRect.Contains(mouseState.Position))
                {
                    Console.WriteLine("Options button clicked"); // Log that the options button was clicked
                    Texture2D optionsBackground = _content.Load<Texture2D>("volcano"); // Load the options menu background
                    Texture2D sliderTrack = _content.Load<Texture2D>("slider"); // Load the slider track texture
                    Texture2D sliderKnob = _content.Load<Texture2D>("knob"); // Load the slider knob texture
                    Texture2D BackButton = _content.Load<Texture2D>("Backbutton"); // Load the slider knob texture
                    _screenManager.ChangeScreen(new OptionsMenu(optionsBackground, _screenManager, sliderTrack,
                        sliderKnob, BackButton, _content, graphicsDevice, this)); // Change to the options menu screen
                }
                // Check if the mouse clicked the "Quit" button
                else if (quitButtonRect.Contains(mouseState.Position))
                {
                    Environment.Exit(0); // Exit the game if the quit button is clicked
                }
            }
        }
    }
}