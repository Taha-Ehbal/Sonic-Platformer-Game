using Microsoft.Xna.Framework; // Importing the main framework for XNA game development
using Microsoft.Xna.Framework.Graphics; // Importing the graphics capabilities
using Microsoft.Xna.Framework.Audio; // Importing audio capabilities
using Microsoft.Xna.Framework.Media; // Importing media playback capabilities
using System.Collections.Generic;
using System.Linq.Expressions; // Importing collections for managing groups of objects

namespace Faster_Game // Defining the namespace for the game
{
    public class Game1 : Game // Main game class inheriting from the Game base class
    {
        private GraphicsDeviceManager _graphics; // Manager for graphics device settings
        private SpriteBatch _spriteBatch; // Sprite batch for drawing 2D textures
        private Texture2D coinTexture;
        private ScreenManager _screenManager; // Use ScreenManager for managing screens
        
        private Texture2D blackTexture; // Texture for a solid black color
        private Song Sega; // Song for the splash screen
        private Song background; // Background music for the game


        // Menu assets
        private Texture2D texture; // Texture for the main menu background
        private Texture2D startbutton; // Texture for the start button
        private Texture2D loadbutton; // Texture for the load button
        private Texture2D optionsbutton; // Texture for the options button
        private Texture2D quitbutton; // Texture for the quit button
        private Texture2D Logo; // Texture for the game's logo

        public Game1() // Constructor for the Game1 class
        {
            _graphics = new GraphicsDeviceManager(this); // Initialize the graphics device manager
            Content.RootDirectory = "Content"; // Set the root directory for content loading
            IsMouseVisible = true; // Make the mouse cursor visible
            _screenManager = new ScreenManager(); // Initialize the screen manager
        }

        protected override void Initialize() // Method for initializing game components
        {
            _graphics.IsFullScreen = false; // Set the game to windowed mode
            _graphics.PreferredBackBufferWidth = 1280; // Set the preferred width of the back buffer
            _graphics.PreferredBackBufferHeight = 720; // Set the preferred height of the back buffer
            _graphics.ApplyChanges(); // Apply the graphics device changes
            base.Initialize(); // Call the base class's initialize method
        }

        protected override void LoadContent() // Method for loading game content
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice); // Create a new sprite batch for drawing
            // Load assets
            texture = Content.Load<Texture2D>("volcano"); // Load the main menu background texture
            startbutton = Content.Load<Texture2D>("mmb/start"); // Load the start button texture
            loadbutton = Content.Load<Texture2D>("mmb/load"); // Load the load button texture
            optionsbutton = Content.Load<Texture2D>("mmb/options"); // Load the options button texture
            quitbutton = Content.Load<Texture2D>("mmb/quit"); // Load the quit button texture
            Logo = Content.Load<Texture2D>("mmb/Logo"); // Load the logo texture
            coinTexture = Content.Load<Texture2D>("coins");
            Sega = Content.Load<Song>("Sega"); // Initiates the song for the splashscreen
            background = Content.Load<Song>("greenhill"); // Initiates the song for the background

            
            // Load assets for screens
            Texture2D optionsBackground = Content.Load<Texture2D>("volcano"); // Load the options menu background
            Texture2D sliderTrack = Content.Load<Texture2D>("slider"); // Load the volume slider track texture
            Texture2D sliderKnob = Content.Load<Texture2D>("knob"); // Load the volume slider knob texture
            Texture2D BackButton = Content.Load<Texture2D>("Backbutton"); // Load the back button texture

            // Load textures for ScreenManager
            _screenManager.LoadContent(Content); // Load content into the screen manager

            // Push the options menu onto the screen manager
            _screenManager.PushScreen(new OptionsMenu(optionsBackground, _screenManager, sliderTrack, 
                sliderKnob, BackButton, Content, GraphicsDevice, _screenManager.Peek())); // Create and push the options menu screen

            // Create black texture after GraphicsDevice is initialized
            blackTexture = new Texture2D(GraphicsDevice, 1, 1); // Create a 1x1 texture
            blackTexture.SetData(new[] { Color.Black }); // Set the texture's color to black

            // Set the black texture in the ScreenManager
            _screenManager.SetBlackTexture(blackTexture); // Assign the black texture to the screen manager

            // Initialize and push screens
            _screenManager.PushScreen(new Splashscreen(Logo, Sega)); // Push the splash screen onto the screen manager
        }

        protected override void Update(GameTime gameTime) // Method for updating game logic
        {
            float delta = (float)(gameTime.ElapsedGameTime.TotalMilliseconds / 1000f);

            // Update the current screen
            _screenManager.Update(delta); // Update the active screen with the delta time

            // Check for screen transitions
            if (_screenManager.Peek() is Splashscreen splash && splash.IsDone()) 
                // Check if the current screen is a splash screen and if it is done
            {
                _screenManager.PopScreen(); // Remove the splash screen from the stack
                _screenManager.PushScreen(new Menu(texture, startbutton, loadbutton, optionsbutton, 
                    quitbutton, _screenManager, Content, background, GraphicsDevice, _screenManager.Peek())); // Push the main menu onto the screen manager
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            // Clear the screen with a black color
            GraphicsDevice.Clear(Color.Black);



            // Draw the current screen (e.g., splash screen, main menu, etc.)
            _screenManager.Draw(_spriteBatch);



            // Call the base class's draw method to handle any additional drawing
            base.Draw(gameTime);
        }



    }
}
