using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

class Enemy
{
    private Color enemyColor = Color.Black; // Color for the enemy
    private Vector2 enemyPosition; // Position of the enemy
    private float enemySpeed = 100f; // Speed at which the enemy moves
    private Texture2D _enemyTexture; // The coin texture (sprite sheet)
    private int moveDirection = 1; // Direction of movement (1 for right, -1 for left)
    private float minX, maxX; // Movement boundaries
    public Rectangle enemyBox; // Hitbox of the enemy
    private Rectangle[] enemyFrame; // Array to hold individual frames of the coin animation
    private int currentFrame; // Index of the current frame for animation
    private float animationTimer; // Timer to manage frame updates
    private float animationInterval = 0.1f; // Time between frame updates (slower speed)

    private int enemyWidth = 52; // Width of the enemy (black vertical rectangle)
    private int enemyHeight = 72; // Height of the enemy (black vertical rectangle)
    private GraphicsDevice graphicsDevice;
    private void InitialiseFrames(Texture2D texture, int totalFrames, int frameWidth, int frameHeight)
    {
        enemyFrame = new Rectangle[totalFrames]; // Creates an array for the frames
        for (int i = 0; i < totalFrames; i++) // Loop through all the frames
        {
            enemyFrame[i] = new Rectangle(i * frameWidth, 0, frameWidth, frameHeight); // Defines each frame's rectangle
        }
    }
    public Enemy(Vector2 startPosition, float minX, float maxX ,Texture2D enemyTexture, GraphicsDevice graphicsDevice)
    {
        _enemyTexture = enemyTexture;
        enemyPosition = startPosition;
        this.minX = minX;
        this.maxX = maxX;
        enemyBox = new Rectangle((int)enemyPosition.X, (int)enemyPosition.Y, enemyWidth, enemyHeight);
        InitialiseFrames(_enemyTexture, 8, 51, 72); // Assume 4 frames, 30x30 pixel per frame
        currentFrame = 0; // Start with the first frame
    }

    public void Update(float delta, Rectangle playerBox)
    {
        // Move the enemy horizontally
        enemyPosition.X += enemySpeed * moveDirection * delta;
        animationTimer += delta;

        // Update the enemy animation frame based on the interval
        if (animationTimer >= animationInterval)
        {
            currentFrame = (currentFrame + 1) % enemyFrame.Length; // Cycle through the frames
            animationTimer = 0f; // Reset the timer
        }
        // Reverse direction if enemy hits the boundaries
        if (enemyPosition.X < minX || enemyPosition.X > maxX)
        {
            moveDirection *= -1; // Change direction
        }

        // Update the hitbox
        enemyBox = new Rectangle((int)enemyPosition.X, (int)enemyPosition.Y, enemyWidth, enemyHeight);

        // Check for collision with the player
        if (CheckCollision(playerBox))
        {
            // Collision logic: For example, reduce player health or trigger other effects
            Console.WriteLine("Enemy collided with player!");
        }
    }

    public bool CheckCollision(Rectangle playerBox)
    {
        return enemyBox.Intersects(playerBox); // Return true if collision occurs
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        
        if (moveDirection == 1)
        {
            spriteBatch.Draw(_enemyTexture, enemyBox, enemyFrame[currentFrame], Color.White);
        }
        else if(moveDirection == -1)
        {
            SpriteEffects spriteEffects = SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(_enemyTexture, enemyBox, enemyFrame[currentFrame], Color.White, 0f, Vector2.Zero, spriteEffects, 0f);
        }
    }
}
