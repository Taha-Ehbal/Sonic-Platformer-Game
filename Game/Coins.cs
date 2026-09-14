using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

class Coins
{
    public class Coin
    {
        private Rectangle _boundingBox; // The bounding box of the coin
        private Texture2D _coinTexture; // The coin texture (sprite sheet)
        private bool _isCollected; // Whether the coin has been collected
        private Rectangle[] coinFrames; // Array to hold individual frames of the coin animation
        private int currentFrame; // Index of the current frame for animation
        private float animationTimer; // Timer to manage frame updates
        private float animationInterval = 0.2f; // Time between frame updates (slower speed)

        // Property to get the bounding box for collision checking
        public Rectangle BoundingBox => _boundingBox;
        // Property to check if the coin is collected
        public bool IsCollected => _isCollected;

        // Method to initialize frames from the sprite sheet
        private void InitialiseFrames(Texture2D texture, int totalFrames, int frameWidth, int frameHeight)
        {
            coinFrames = new Rectangle[totalFrames]; // Creates an array for the frames
            for (int i = 0; i < totalFrames; i++) // Loop through all the frames
            {
                coinFrames[i] = new Rectangle(i * frameWidth, 0, frameWidth, frameHeight); // Defines each frame's rectangle
            }
        }

        public Coin(Texture2D coinTexture, Vector2 position)
        {
            _coinTexture = coinTexture;
            _boundingBox = new Rectangle((int)position.X, (int)position.Y, 30, 30); // Adjust for sprite sheet dimensions
            _isCollected = false;
            InitialiseFrames(_coinTexture, 3, 160, 130); // Assume 4 frames, 30x30 pixel per frame
            currentFrame = 0; // Start with the first frame
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!_isCollected)
            {
                // Draw the current frame of the coin sprite sheet
                spriteBatch.Draw(_coinTexture, _boundingBox, coinFrames[currentFrame], Color.White);
            }
        }

        public void Update(Rectangle playerBoundingBox, float delta)
        {
            animationTimer += delta;

            // Update the coin animation frame based on the interval
            if (animationTimer >= animationInterval)
            {
                currentFrame = (currentFrame + 1) % coinFrames.Length; // Cycle through the frames
                animationTimer = 0f; // Reset the timer
            }

            // Check for collision with the player
            if (!_isCollected && _boundingBox.Intersects(playerBoundingBox))
            {
                _isCollected = true; // Mark the coin as collected
            }
        }
    }
}
