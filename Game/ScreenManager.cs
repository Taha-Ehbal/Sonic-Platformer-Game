using Faster_Game;
using Faster_Game.screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics; 
using Microsoft.Xna.Framework.Media;
using SharpDX.Direct3D9;
using System.Collections.Generic;

// Class to manage different screens in the game
public class ScreenManager
{
    private readonly Stack<iScreen> _screens = new Stack<iScreen>(); // Stack to hold screens
    internal Texture2D blackTexture; // Texture to use for black color

    public Texture2D backgroundTexture { get; internal set; } // Background texture for screens
    public Texture2D playerTexture { get; internal set; } // Texture for the player
    public Texture2D BlackTexture { get; private set; } // Property for black texture
    public float Volume { get; set; } = 0.5f; // Default volume level
    private ContentManager content;
    private GraphicsDevice graphicsDevice;
    public Song BackgroundSong { get; set; }
    private ScreenManager screenmanager;
    // Method to set the volume of the Mediaplayer
    public void SetVolume(float volume)
    {
        MediaPlayer.Volume = volume; // Set MediaPlayer volume
    }

    // Method to load content for the ScreenManager
    public void LoadContent(ContentManager content)
    {
        // Empty for now; can be expanded to load textures and other content
    }

    // Method to set the black texture
    public void SetBlackTexture(Texture2D blackTexture)
    {
        BlackTexture = blackTexture; // Correct assignment
    }



    // Method to push a new screen onto the stack
    public void PushScreen(iScreen screen)
    {
        _screens.Push(screen); // Add screen to the stack
    }

    // Method to pop the top screen off the stack
    public void PopScreen()
    {
        if (_screens.Count > 0) // Check if there are screens to pop
        {
            _screens.Pop(); // Remove the top screen
        }
    }

    // Method to change the current screen
    public void ChangeScreen(iScreen newScreen)
    {
        _screens.Clear(); // Clear the stack before adding the new screen
        _screens.Push(newScreen); // Push the new screen onto the stack
    }

    // Method to update the current screen
    public void Update(float delta)
    {
        if (_screens.Count > 0) // Check if there are any screens
        {
            _screens.Peek().Update(delta); // Update the top screen
        }
    }

    // Method to draw the current screen
    public void Draw(SpriteBatch spriteBatch)
    {
        if (_screens.Count > 0) // Check if there are any screens
        {
            _screens.Peek().Draw(spriteBatch); // Draw the top screen
        }
    }

    // Method to check if there are no screens
    public bool IsEmpty()
    {
        return _screens.Count == 0; // Return true if the stack is empty
    }

    // Method to peek at the current top screen
    public iScreen Peek()
    {
        return _screens.Count > 0 ? _screens.Peek() : null; // Return the top screen if available
    }
    public void SwitchMenu()
    {
        Texture2D texture = content.Load<Texture2D>("volcano");
        Texture2D startbutton = content.Load<Texture2D>("mmb/start");
        Texture2D loadbutton = content.Load<Texture2D>("mmb/load");
        Texture2D optionsbutton = content.Load<Texture2D>("mmb/options");
        Texture2D quitbutton = content.Load<Texture2D>("mmb/quit");
        Texture2D Logo = content.Load<Texture2D>("mmb/Logo");
        Song background = content.Load<Song>("greenhill"); // initiates the song for the background

        PopScreen(); // Remove option menu


        PushScreen(new Menu(texture, startbutton, loadbutton, optionsbutton, quitbutton, screenmanager, content, background, graphicsDevice, Peek()));
    }
}
