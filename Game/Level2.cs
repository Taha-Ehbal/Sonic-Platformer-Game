using Faster_Game;
using Faster_Game.screens;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Microsoft.Xna.Framework.Content;
using static Coins;
using System.Linq;

class Level2 : iScreen
{
    private Texture2D backgroundTexture; //background picture
    private float backgroundPositionX = 0;
    private float backgroundSpeed = 3f;
    private Player player;
    private List<Rectangle> platforms;

    private Rectangle playerbox;
    private Texture2D blackpixel;
    private Texture2D enddoor;
    private Rectangle endbox = new Rectangle(4550, -300, 50, 100);
    private List<Enemy> enemies;
    private List<Coin> coins;
    private int score;
    private ScreenManager screenManager;
    private GraphicsDevice graphicsDevice;
    private ContentManager content;
    private SpriteFont font;
    private Matrix cameraMatrix;
    private Vector2 cameraPosition;
    private Texture2D platformTexture;
    public Level2(Texture2D _backgroundTexture, Texture2D _idleTexture, Texture2D _runningTexture, Texture2D _jumpingTexture,
                  Texture2D _walkingTexture, Texture2D _enemyTexture, GraphicsDevice graphicsDevice,
                  Texture2D coinTexture, ContentManager content, ScreenManager screenManager)
    {
        // Initialize lists
        coins = new List<Coin>();
        enemies = new List<Enemy>();
        platforms = new List<Rectangle>();


        // Score initialization
        score = 0;



        // Screen manager and content
        this.screenManager = screenManager;
        this.content = content;

        // Background and player
        backgroundTexture = _backgroundTexture;
        player = new Player(_idleTexture, _runningTexture, _jumpingTexture, new Vector2(200, 200), _walkingTexture);
        platformTexture = content.Load<Texture2D>("PlatformTexture");
        _enemyTexture = content.Load<Texture2D>("knuckles");

        // Platforms

        // Platforms (Longer and Higher Adjustments)
        // Initial Horizontal Platforms
        AddPlatform(100, 500, 400, 50);  // Starting platform
        AddPlatform(600, 400, 300, 50);  // Slightly raised
        AddPlatform(900, 300, 500, 50);  // Higher, longer platform

        AddPlatform(400, 200, 300, 50);  // Higher, longer platform
        AddPlatform(900, 100, 300, 50);  // Higher, longer platform
        AddPlatform(400, 0, 300, 50);  // Higher, longer platform
        AddPlatform(1300, -100, 300, 50);  // Higher, longer platform
        AddPlatform(1900, -200, 300, 50);  // Higher, longer platform
        AddPlatform(2300, -300, 300, 50);  // Higher, longer platform
        AddPlatform(1800, -400, 300, 50);  // Higher, longer platform
        AddPlatform(2500, -500, 300, 50);  // Higher, longer platform
        AddPlatform(3000, -600, 300, 50);  // Higher, longer platform
        AddPlatform(3800, -500, 300, 50);  // Higher, longer platform
        AddPlatform(4300, -400, 300, 50);  // Higher, longer platform

        // Coins maker
        foreach (var platform in platforms)
        {
            for (int j = platform.X + 20; j < platform.X + platform.Width; j += 100)
            {
                // Position coins slightly above each platform
                coins.Add(new Coin(coinTexture, new Vector2(j, platform.Y - 40)));
            }
        }


        // Initialize enemies
        blackpixel = new Texture2D(graphicsDevice, 1, 1);
        blackpixel.SetData(new Color[] { Color.Black });




        //enemy maker, more efficient
        for (int i = 0; i < platforms.Count; i++)
        {
            // Add one enemy per platform, adjust the position and movement range
            var platform = platforms[i];
            float enemyX = platform.X + platform.Width / 2; // Center the enemy on the platform
            float minX = platform.X + 50; // Minimum range (slightly inside the platform)
            float maxX = platform.X + platform.Width - 50; // Maximum range (slightly inside the platform)

            // Add the enemy if the platform is long enough
            if (platform.Width > 400 && platform.X < 8000)
            {
                enemies.Add(new Enemy(new Vector2(enemyX, platform.Y - 60), minX, maxX, _enemyTexture, graphicsDevice));
            }
        }


        this.graphicsDevice = graphicsDevice;
    }

    public void AddPlatform(int x, int y, int width, int height)
    {
        platforms.Add(new Rectangle(x, y, width, height));
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(backgroundTexture, new Rectangle(Convert.ToInt32(backgroundPositionX), 0, 1280, 720), Color.White);
        spriteBatch.Draw(backgroundTexture, new Rectangle(Convert.ToInt32(backgroundPositionX + backgroundTexture.Width), 0, 1280, 720), Color.White);
        spriteBatch.End();

        spriteBatch.Begin(transformMatrix: cameraMatrix);

        player.Draw(spriteBatch);

        //end door





        enddoor = new Texture2D(graphicsDevice, 1, 1);
        enddoor.SetData(new Color[] { Color.White });
        spriteBatch.Draw(enddoor, endbox, Color.White);

        foreach (var platform in platforms)
        {
            float scaleX = platform.Width / (float)platformTexture.Width;
            float scaleY = platform.Height / (float)platformTexture.Height;

            spriteBatch.Draw(platformTexture, new Vector2(platform.X, platform.Y), null, Color.White, 0f,
                             Vector2.Zero, new Vector2(scaleX, scaleY), SpriteEffects.None, 0f);
        }

        // Draw enemies
        foreach (var enemy in enemies)
        {
            enemy.Draw(spriteBatch);
        }

        // Draw coins
        foreach (var coin in coins)
        {
            coin.Draw(spriteBatch);
        }

        spriteBatch.End();

        spriteBatch.Begin();
        font = content.Load<SpriteFont>("scorefont");
        spriteBatch.DrawString(font, $"{score} Coins collected", new Vector2(10, 10), Color.Black);
        spriteBatch.DrawString(font, $"{player.heart} Hearts left", new Vector2(550, 10), Color.Black);

        if (player.timedinvincibility > 0)
        {
            spriteBatch.DrawString(font, $"{player.timedinvincibility}", new Vector2(650, playerbox.Y + 65), Color.Black);
        }

        spriteBatch.DrawString(font, $"{Math.Ceiling(player.gameTimer)}", new Vector2(1200, 15), Color.Black);
        spriteBatch.End();
    }

    public void Update(float delta)
    {
        player.Update(delta, platforms);
        // Update score and coins
        foreach (var coin in coins.ToList())
        {
            coin.Update(player.BoundingBox, delta);

            if (coin.IsCollected)
            {
                score++;
                coins.Remove(coin);
            }
        }

        // Update enemies
        foreach (var enemy in enemies.ToList())
        {
            enemy.Update(delta, player.BoundingBox);

            Rectangle intersection = Rectangle.Intersect(player.BoundingBox, enemy.enemyBox);
            //horizontal into enemy
            if (intersection.Width < intersection.Height)
            {
                if (enemy.CheckCollision(player.BoundingBox))
                {
                    player.TakeDamage(1);
                }
            }
            //Vertical into enemy
            if (intersection.Width > intersection.Height)
            {
                enemies.Remove(enemy);
            }
        }
            if (player.BoundingBox.Intersects(endbox) && coins.Count == 0)
            {
                Environment.Exit(0);
            }
            // Pause menu
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                screenManager.PushScreen(new Pausemenu(backgroundTexture, font, content, screenManager, graphicsDevice));
            }

            // Camera following player
            cameraPosition = player.playerPosition - new Vector2(1280 / 2, 720 / 2);
            cameraMatrix = Matrix.CreateTranslation(-cameraPosition.X, -cameraPosition.Y, 0);

            // Check if player dies
            if (player.heart <= 0 || player.playerPosition.Y > 900)
            {
                screenManager.PushScreen(new Deathscreen(backgroundTexture, font, content, screenManager, graphicsDevice, "Level2"));
            }

            // Move background for parallax effect
            backgroundPositionX -= backgroundSpeed * delta;
            if (backgroundPositionX <= -backgroundTexture.Width)
            {
                backgroundPositionX = 0;
            }
        }
    }
