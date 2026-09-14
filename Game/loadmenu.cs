using Faster_Game.screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class loadmenu : iScreen
{
    private Texture2D preview1;
    private Texture2D preview2;
    private Texture2D preview3;
    private Rectangle preview1Rect = new Rectangle(57, 400, 350, 200); //130 between each 50 on sides
    private Rectangle preview2Rect = new Rectangle(464, 400, 350, 200);
    private Rectangle preview3Rect = new Rectangle(871, 400, 350, 200);
    private Texture2D blackpixel;
    private Rectangle backg = new Rectangle(0,0, 1280,720);
    private GraphicsDevice graphicsDevice;
    private ContentManager _content;
    private ScreenManager _screenManager;
    public loadmenu(Texture2D preview1, Texture2D preview2, Texture2D preview3, GraphicsDevice graphicsDevice, ContentManager content, ScreenManager screenManager)
    {
        this.preview1 = preview1;
        this.preview2 = preview2;
        this.preview3 = preview3;
        this.graphicsDevice = graphicsDevice;
        _content = content;
        _screenManager = screenManager;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Texture2D blackpixel = new Texture2D(graphicsDevice, 1, 1);
        blackpixel.SetData(new Color[] { Color.Black });
        spriteBatch.Begin();
        spriteBatch.Draw(blackpixel, backg, Color.White);
        spriteBatch.Draw(preview1, preview1Rect, Color.White);
        spriteBatch.Draw(preview2, preview2Rect, Color.White);
        spriteBatch.Draw(preview3, preview3Rect, Color.White);
        spriteBatch.End();
    }

    public void Update(float delta)
    {
        MouseState mouseState = Mouse.GetState();
        if (mouseState.LeftButton == ButtonState.Pressed && preview1Rect.Contains(mouseState.Position))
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
        else if(mouseState.LeftButton == ButtonState.Pressed && preview2Rect.Contains(mouseState.Position))
        {
            // Handle starting the game
            Texture2D backgroundTexture = _content.Load<Texture2D>("skybackground"); // Load the level background
            Texture2D idleTexture = _content.Load<Texture2D>("sonic/idle"); // Load idle animation
            Texture2D runningTexture = _content.Load<Texture2D>("sonic/running"); // Load running animation
            Texture2D jumpingTexture = _content.Load<Texture2D>("sonic/jumping"); // Load jumping animation
            Texture2D walkingTexture = _content.Load<Texture2D>("sonic/walking"); // Load walking animation

            Texture2D coinTexture = _content.Load<Texture2D>("coins"); // Load coins animation

            Texture2D enemyTexture = new Texture2D(graphicsDevice, 1, 1);
            enemyTexture.SetData(new[] { Color.Black });
            _screenManager.ChangeScreen(new Level2(backgroundTexture, idleTexture, runningTexture,
                jumpingTexture, walkingTexture, enemyTexture, graphicsDevice, coinTexture, _content, _screenManager)); 
            // Change to Level2 screen with the loaded textures
        }
        else if (mouseState.LeftButton == ButtonState.Pressed && preview3Rect.Contains(mouseState.Position))
        {
            // Handle starting the game
            Texture2D backgroundTexture = _content.Load<Texture2D>("volcano"); // Load the level background
            Texture2D idleTexture = _content.Load<Texture2D>("sonic/idle"); // Load idle animation
            Texture2D runningTexture = _content.Load<Texture2D>("sonic/running"); // Load running animation
            Texture2D jumpingTexture = _content.Load<Texture2D>("sonic/jumping"); // Load jumping animation
            Texture2D walkingTexture = _content.Load<Texture2D>("sonic/walking"); // Load walking animation

            Texture2D coinTexture = _content.Load<Texture2D>("coins"); // Load coins animation

            Texture2D enemyTexture = new Texture2D(graphicsDevice, 1, 1);
            enemyTexture.SetData(new[] { Color.Black });
            _screenManager.ChangeScreen(new Level3(backgroundTexture, idleTexture, runningTexture,
                jumpingTexture, walkingTexture, enemyTexture, graphicsDevice, coinTexture, _content, _screenManager));
            // Change to Level3 screen with the loaded textures
        }
    }
}

