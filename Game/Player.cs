using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Diagnostics;
using System;
using System.Drawing.Text;
using System.Threading;
using System.Timers;
using SharpDX.Direct3D9;

class Player
{
    private Texture2D idleTexture; // Sprite sheet for idle animation
    private Texture2D runningTexture; // Sprite sheet for running animation
    private Texture2D jumpingTexture; // Sprite sheet for jumping animation
    private Texture2D walkingTexture; // Sprite sheet for walking animation

    private Rectangle endbox = new Rectangle(8550, 150, 50, 100);

    private float playerSpeed = 600f; // max speed
    private float walkingSpeed = 150f; // Walking speed
    private float jumpSpeed = 350f; // Jump force
    public Vector2 playerPosition; // Position of the player
    private Vector2 playerVelocity; // Velocity of the player
    private bool isOnGround = false; // Check if the player is on the ground
    // Acceleration and deceleration
    private float acceleration = 1000f; // How fast the player accelerates
    private float deceleration = 1500f; // How fast the player slows down

    public int heart = 3;
    public float gameTimer;
    private enum AnimationState //stores the animation that plays
    {
        Idle,
        Running,
        Jumping,
        Walking,
    }

    private AnimationState currentState; // Current animation state
    private Rectangle[] playerFrames; // Array to hold individual frames
    private int currentFrame; // Index of the current frame
    private float animationTimer; // Timer to manage frame updates
    private float animationInterval; // Time between frame updates
    public float invincibilityTimer;
    private float invincibilityDuration = 3;
    public int timedinvincibility;

    //stores the hitbox for the player
    public Rectangle BoundingBox => new Rectangle((int)playerPosition.X, (int)playerPosition.Y, 38, 42);

    public Player(Texture2D _idleTexture, Texture2D _runningTexture, Texture2D _jumpingTexture, Vector2 startPosition, Texture2D _walkingTexture)
    {   //stores the spritesheets passed from menu class
        idleTexture = _idleTexture;
        runningTexture = _runningTexture;
        jumpingTexture = _jumpingTexture;
        walkingTexture = _walkingTexture;

        playerPosition = startPosition; // Set initial player position
        currentState = AnimationState.Idle; // Start in idle state
        InitialiseFrames(idleTexture, 9, 40, 40); // Initialize idle animation frames
    }

    // Method to initialise frames for animations
    private void InitialiseFrames(Texture2D texture, int totalFrames, int frameWidth, int frameHeight)
    {
        playerFrames = new Rectangle[totalFrames]; // Creates an array for the frames
        for (int i = 0; i < totalFrames; i++) // Loop through all the frames
        {
            playerFrames[i] = new Rectangle(i * frameWidth, 0, frameWidth, frameHeight); // Defines each frame's rectangle
        }
    }

    public void Update(float delta, List<Rectangle> platforms)
    {
        animationTimer += delta;
        gameTimer +=delta;
        // Update the current frame based on the animation timer
        if (animationTimer >= animationInterval)
        {
            currentFrame = (currentFrame + 1) % playerFrames.Length; // Update frame cyclically
            animationTimer = 0f; // Reset the timer
        }
        
        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= delta; // Decrease the timer by the elapsed time
            timedinvincibility = (int)Math.Ceiling(invincibilityTimer);
        }

        // Get keyboard input
        KeyboardState state = Keyboard.GetState();
        HandleMovement(state, delta);
        ApplyGravity(delta);
        CheckCollisions(platforms);
        UpdateAnimation(); // Ensure animation is updated based on state
    }
    public void TakeDamage(int damage)
    {
        // Only take damage if the invincibility timer is not active
        if (invincibilityTimer <= 0)
        {
            heart -= damage; // Reduce the player's health
            invincibilityTimer = invincibilityDuration; // Start the invincibility timer

        }
    }

    private void HandleMovement(KeyboardState state, float delta)
    {
        // Handle horizontal movement and determine animation state
        if (state.IsKeyDown(Keys.Right))
        {
            playerVelocity.X += acceleration * delta; // Gradually increase velocity
            if (playerVelocity.X > playerSpeed) playerVelocity.X = playerSpeed; // Cap at player speed
        }
        else if (state.IsKeyDown(Keys.Left))
        {
            playerVelocity.X -= acceleration * delta; // Gradually decrease velocity
            if (playerVelocity.X < -playerSpeed) playerVelocity.X = -playerSpeed; // Cap at player speed
        }
        else if (isOnGround) // Check for idle state only when on ground
        {
            if (playerVelocity.X > 0)
            {
                playerVelocity.X -= deceleration * delta; // Slow down to the right
                if (playerVelocity.X < 0) playerVelocity.X = 0; // Prevent overshoot
            }
            else if (playerVelocity.X < 0)
            {
                playerVelocity.X += deceleration * delta; // Slow down to the left
                if (playerVelocity.X > 0) playerVelocity.X = 0; // Prevent overshoot
            }
            
            //Set idle state if velocity is near zero
            if (Math.Abs(playerVelocity.X) < 0.1f && isOnGround)
            {
                currentState = AnimationState.Idle;
            }
        }

        // Determine the animation state based on speed
        if (isOnGround)
        {
            if (Math.Abs(playerVelocity.X) > 150)
            {
                currentState = AnimationState.Running; // Switch to running if speed exceeds 150
            }
            
            else if (Math.Abs(playerVelocity.X) > 0)
            {
                currentState = AnimationState.Walking; // Switch to walking if moving but below 150
            }
            else if(!state.IsKeyDown(Keys.R))
            {
                currentState = AnimationState.Idle; // Set to idle if not moving
            }
        }

        playerPosition.X += playerVelocity.X * delta;

        //Handle jumping
        if (state.IsKeyDown(Keys.Up) && isOnGround)
        {
            playerVelocity.Y = -jumpSpeed; // Apply jump velocity
            isOnGround = false; // Set the player as not on the ground
            currentState = AnimationState.Jumping; // Change to jumping state
        }
    }


    private void ApplyGravity(float delta)
    {
        playerVelocity.Y += 500f * delta; // Apply gravity
        playerPosition.Y += playerVelocity.Y * delta; // Update vertical position
    }

    private void CheckCollisions(List<Rectangle> platforms)
    {
        isOnGround=false;
        // Platform collisions
        
        foreach (var platform in platforms)
        {

            if (BoundingBox.Intersects(platform))
            {
                Rectangle intersection = Rectangle.Intersect(BoundingBox, platform);

                // Horizontal collision
                if (intersection.Width < intersection.Height)
                {
                    if (playerPosition.X < platform.X) // Colliding with the left edge
                    {
                        playerPosition.X -= intersection.Width; // Move player left
                    }
                    else // Colliding with the right edge
                    {
                        playerPosition.X += intersection.Width; // Move player right
                    }
                }
                else // Vertical collision
                {
                    if (playerPosition.Y < platform.Y) // Colliding with the top edge
                    {
                        playerPosition.Y -= intersection.Height; // Move player up
                        playerVelocity.Y = 0; // Reset vertical velocity
                        isOnGround = true; // Set the player as on the ground
                    }
                    else // Colliding with the bottom edge
                    {
                        playerPosition.Y += intersection.Height; // Move player down
                        playerVelocity.Y = 0; // Reset vertical velocity
                    }
                }
            }
        }
    }


    private void UpdateAnimation()
    {
        switch (currentState)
        {
            case AnimationState.Idle:
                animationInterval = 0.15f;
                InitialiseFrames(idleTexture, 9, 40, 40); // Idle: 9 frames, 40x40
                break;
            case AnimationState.Running:
                animationInterval = 0.1f;
                InitialiseFrames(runningTexture, 4, 40, 40); // Running: 4 frames, 40x40
                break;
            case AnimationState.Jumping:
                animationInterval = 0.1f; // Adjust if needed
                InitialiseFrames(jumpingTexture, 5, 30, 30); // Jumping: 5 frames, 30x30
                break;
            case AnimationState.Walking:
                animationInterval = 0.1f; // Adjust if needed
                InitialiseFrames(walkingTexture, 5, 40, 40); // Walking: 5 frames, 30x30
                break;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Texture2D textureToDraw = currentState == AnimationState.Running ? runningTexture :
                                  currentState == AnimationState.Jumping ? jumpingTexture :
                                  currentState == AnimationState.Walking ? walkingTexture : idleTexture;

        // flips the sprite horizontally if the player is moving left
        SpriteEffects spriteEffects = playerVelocity.X < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

        // Check if currentFrame is within valid bounds before drawing
        if (currentFrame >= 0 && currentFrame < playerFrames.Length)
        {
            spriteBatch.Draw(textureToDraw, playerPosition, playerFrames[currentFrame], Color.White, 0f, Vector2.Zero, 1f, spriteEffects, 0f);
        }
    }

}
