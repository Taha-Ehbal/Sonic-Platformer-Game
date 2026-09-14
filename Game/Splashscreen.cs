using Faster_Game.screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;

// Class to represent the splash screen of the game
class Splashscreen : iScreen
{
    private Texture2D Logo; // Texture for the logo to be displayed
    private Song splashScreenMusic; // Declare a variable for the song
    private float fadeAlpha = 1f; // Alpha value for fading effect
    private float fadeSpeed = 0.2f; // Speed of fading
    private float displayTimer = 1f; // Timer to control display duration
    private bool isFadingOut = false; // Flag to check if fading out
    private bool isDone = false; // Flag to indicate if splash screen is done

    // Constructor that initializes the logo and music
    public Splashscreen(Texture2D _Logo, Song music) // Constructor with music
    {
        Logo = _Logo; // Assign the logo texture
        splashScreenMusic = music; // Assign the music track
    }

    // Method to draw the splash screen
    public void Draw(SpriteBatch spriteBatch)
    {
        var origin = new Vector2(Logo.Width / 2f, Logo.Height / 2f); // Calculate origin for centering
        // Draw the logo with fading effect
        spriteBatch.Begin();
        spriteBatch.Draw(Logo, new Vector2(1280 / 2f, 720 / 2f), null, Color.White * fadeAlpha, 
            0f, origin, 1f, SpriteEffects.None, 0f);
        spriteBatch.End();
    }

    // Method to update the splash screen state
    public void Update(float delta)
    {
        displayTimer -= delta; // Decrease display timer by elapsed time

        if (displayTimer <= 0 && !isFadingOut) // Check if timer is up and not already fading
        {
            isFadingOut = true; // Start fading out
        }

        if (isFadingOut) // If fading out
        {
            fadeAlpha -= fadeSpeed * delta; // Decrease alpha for fade effect
            if (fadeAlpha <= 0) // Check if fully faded
            {
                fadeAlpha = 0; // Clamp alpha to 0
                isDone = true; // Set done flag
            }
        }

        // Start playing music at 3 seconds (3000 milliseconds)
        if (!MediaPlayer.IsRepeating) // Check if music is not repeating
        {
            MediaPlayer.Play(splashScreenMusic, TimeSpan.FromSeconds(0)); // Start music at 3 seconds
            MediaPlayer.IsRepeating = true; // Loop the music if desired
        }
    }

    // Method to check if the splash screen is done
    public bool IsDone()
    {
        if (isDone) // If splash screen is done
        {
            MediaPlayer.IsRepeating = false;
            //MediaPlayer.Stop(); // Stop the music when done
        }
        return isDone; // Return done status
    }
}