using Faster_Game;
using Faster_Game.screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
class Pausemenu : iScreen
{
    private Texture2D backgroundtexture;
    private SpriteFont font;
    private string message = "What would you like to do?";
    private string resume = "Press Enter to go back to playing";
    private string Menu = "Press L to go to the main menu";
    private string Options = "Press O to go to the Options menu";
    private ScreenManager screenManager;
    private ContentManager content;
    private Texture2D texture;
    private Texture2D startbutton;
    private Texture2D loadbutton;
    private Texture2D optionsbutton;
    private Texture2D quitbutton;
    private Texture2D Logo;
    private Song background;
    public GraphicsDevice graphicsDevice;

    private Texture2D sky;
    private float backgroundPositionX = 0;
    private float backgroundSpeed = 5f;

    public Pausemenu(Texture2D background, SpriteFont font, ContentManager content, ScreenManager screenManager, GraphicsDevice graphicsDevice)
    {
        this.screenManager = screenManager;
        backgroundtexture = background;
        this.font = font;
        this.content = content;
        this.graphicsDevice = graphicsDevice;
        sky = content.Load<Texture2D>("sky"); // Load sky animation
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(sky, new Vector2(backgroundPositionX, 0), Color.White);
        spriteBatch.Draw(sky, new Vector2(backgroundPositionX + sky.Width, 0), Color.White);
        spriteBatch.DrawString(font, message, new Vector2(350, 100), Color.Red);
        spriteBatch.DrawString(font, resume, new Vector2(300, 250), Color.Black);
        spriteBatch.DrawString(font, Menu, new Vector2(300, 400), Color.Black);
        spriteBatch.DrawString(font, Options, new Vector2(300, 550), Color.Black);
        spriteBatch.End();
    }

    public void Update(float delta)
    {
        backgroundPositionX -= backgroundSpeed * delta;
        if (backgroundPositionX <= -sky.Width)
        {
            backgroundPositionX = 0;
        }

        if (Keyboard.GetState().IsKeyDown(Keys.Enter))
        {

           screenManager.PopScreen(); // Resume to the previous game screen
        }
        if (Keyboard.GetState().IsKeyDown(Keys.L))
        {
            texture = content.Load<Texture2D>("volcano");
            startbutton = content.Load<Texture2D>("mmb/start");
            loadbutton = content.Load<Texture2D>("mmb/load");
            optionsbutton = content.Load<Texture2D>("mmb/options");
            quitbutton = content.Load<Texture2D>("mmb/quit");
            Logo = content.Load<Texture2D>("mmb/Logo");
            background = content.Load<Song>("greenhill"); // initiates the song for the background
            screenManager.ChangeScreen(new Menu(texture, startbutton, loadbutton, optionsbutton, 
                quitbutton, screenManager, content, background, graphicsDevice, this));
        }
        if (Keyboard.GetState().IsKeyDown(Keys.O))
        {
            Console.WriteLine("Options button clicked"); // Log that the options button was clicked
            Texture2D optionsBackground = content.Load<Texture2D>("volcano"); // Load the options menu background
            Texture2D sliderTrack = content.Load<Texture2D>("slider"); // Load the slider track texture
            Texture2D sliderKnob = content.Load<Texture2D>("knob"); // Load the slider knob texture
            Texture2D BackButton = content.Load<Texture2D>("Backbutton"); // Load the slider knob texture
            screenManager.ChangeScreen(new OptionsMenu(optionsBackground, screenManager, sliderTrack,
                sliderKnob, BackButton, content, graphicsDevice, this)); // Change to the options menu screen
        }
    }
}

