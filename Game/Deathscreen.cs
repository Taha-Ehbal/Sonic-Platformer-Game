using Faster_Game;
using Faster_Game.screens;
using Microsoft.VisualBasic.Logging;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

class Deathscreen : iScreen
{
    private string levelToRestart; // Track the level to restart
    private Texture2D backgroundtexture;
    private SpriteFont font;
    private string message = "            You Died!\n\n\n\n Press Enter to restart \n\n\n  Escape for main menu";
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
    public Deathscreen(Texture2D background, SpriteFont font, ContentManager content, ScreenManager screenManager, GraphicsDevice graphicsDevice
    , string levelToRestart)
    {
        this.screenManager = screenManager;
        backgroundtexture = background;
        this.font = font;
        this.content = content;
        this.graphicsDevice = graphicsDevice;
        this.levelToRestart = levelToRestart;
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(backgroundtexture, new Rectangle(0, 0, 1280, 720), Color.White);
        spriteBatch.DrawString(font, message, new Vector2(360, 100), Color.Red);
        spriteBatch.End();
    }

    public void Update(float delta)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            screenManager.PopScreen();
            texture = content.Load<Texture2D>("volcano");
            startbutton = content.Load<Texture2D>("mmb/start");
            loadbutton = content.Load<Texture2D>("mmb/load");
            optionsbutton = content.Load<Texture2D>("mmb/options");
            quitbutton = content.Load<Texture2D>("mmb/quit");
            Logo = content.Load<Texture2D>("mmb/Logo");
            background = content.Load<Song>("greenhill"); // initiates the song for the background
            screenManager.ChangeScreen(new Menu(texture, startbutton, loadbutton, optionsbutton, quitbutton,
                screenManager, content, background, graphicsDevice, this));

        }
        if (Keyboard.GetState().IsKeyDown(Keys.Enter))
        {
            if (levelToRestart == "Level1")
            {
                Texture2D backgroundTexture = content.Load<Texture2D>("seamlesss"); // Load the level background
                Texture2D idleTexture = content.Load<Texture2D>("sonic/idle"); // Load idle animation
                Texture2D runningTexture = content.Load<Texture2D>("sonic/running"); // Load running animation
                Texture2D jumpingTexture = content.Load<Texture2D>("sonic/jumping"); // Load jumping animation
                Texture2D walkingTexture = content.Load<Texture2D>("sonic/walking"); // Load walking animation
                Texture2D coinTexture = content.Load<Texture2D>("coins"); // Load coins animation
                Texture2D enemyTexture = new Texture2D(graphicsDevice, 1, 1);
                enemyTexture.SetData(new[] { Color.Black });
                screenManager.ChangeScreen(new Level1(backgroundTexture, idleTexture, runningTexture,
                    jumpingTexture, walkingTexture, enemyTexture, graphicsDevice, coinTexture, content, screenManager));
                // Change to Level1 screen with the loaded textures
            }
            else if (levelToRestart == "Level2")
            {
                // Handle starting the game
                Texture2D backgroundTexture = content.Load<Texture2D>("skybackground"); // Load the level background
                Texture2D idleTexture = content.Load<Texture2D>("sonic/idle"); // Load idle animation
                Texture2D runningTexture = content.Load<Texture2D>("sonic/running"); // Load running animation
                Texture2D jumpingTexture = content.Load<Texture2D>("sonic/jumping"); // Load jumping animation
                Texture2D walkingTexture = content.Load<Texture2D>("sonic/walking"); // Load walking animation

                Texture2D coinTexture = content.Load<Texture2D>("coins"); // Load coins animation

                Texture2D enemyTexture = new Texture2D(graphicsDevice, 1, 1);
                enemyTexture.SetData(new[] { Color.Black });
                screenManager.ChangeScreen(new Level2(backgroundTexture, idleTexture, runningTexture,
                    jumpingTexture, walkingTexture, enemyTexture, graphicsDevice, coinTexture, content, screenManager)); 
                // Change to Level1 screen with the loaded textures
            }
            else if (levelToRestart == "Level3")
            {
                // Handle starting the game
                Texture2D backgroundTexture = content.Load<Texture2D>("skybackground"); // Load the level background
                Texture2D idleTexture = content.Load<Texture2D>("sonic/idle"); // Load idle animation
                Texture2D runningTexture = content.Load<Texture2D>("sonic/running"); // Load running animation
                Texture2D jumpingTexture = content.Load<Texture2D>("sonic/jumping"); // Load jumping animation
                Texture2D walkingTexture = content.Load<Texture2D>("sonic/walking"); // Load walking animation

                Texture2D coinTexture = content.Load<Texture2D>("coins"); // Load coins animation

                Texture2D enemyTexture = new Texture2D(graphicsDevice, 1, 1);
                enemyTexture.SetData(new[] { Color.Black });
                screenManager.ChangeScreen(new Level3(backgroundTexture, idleTexture, runningTexture,
                    jumpingTexture, walkingTexture, enemyTexture, graphicsDevice, coinTexture, content, screenManager)); 
                // Change to Level1 screen with the loaded textures
            }
        }
    }
}

