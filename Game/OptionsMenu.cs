using Faster_Game.screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

class OptionsMenu : iScreen
{
    public Texture2D optionsBackground; // Background texture for the options menu
    public readonly ScreenManager _screenManager; // instantiates the ScreenManager for managing screens
    public VolumeSlider volumeSlider; // Slider for adjusting the volume
    private iScreen previousScreen;

    public Texture2D Backbutton;
    Rectangle backbuttonarea = new Rectangle(30, 30, 60, 60);
    public GraphicsDevice graphicsDevice;
    ContentManager Content;
    Texture2D texture;
    Texture2D startbutton;
    Texture2D loadbutton;
    Texture2D optionsbutton;
    Texture2D quitbutton;
    Texture2D Logo;
    Song background;
    // Constructor for OptionsMenu, initializes background, ScreenManager, and VolumeSlider
    public OptionsMenu(Texture2D background, ScreenManager screenManager, Texture2D sliderTrack, Texture2D sliderKnob,
        Texture2D BackButton, ContentManager content, GraphicsDevice graphicsDevice, iScreen previousScreen) // Volume slider initialization
    {
        optionsBackground = background; // set the background texture for the options menu
        _screenManager = screenManager; // set the screen manager for screen transitions
        this.Backbutton = BackButton;
        this.previousScreen = previousScreen;
        this.graphicsDevice = graphicsDevice;
        Content = content;
        // Define the slider area where the volume slider will be displayed
        Rectangle sliderArea = new Rectangle(300, 300, 600, 100); // Slider position and size (adjust as needed)
        volumeSlider = new VolumeSlider(sliderTrack, sliderKnob, sliderArea, _screenManager.Volume, content, screenManager);
    }

    // Draw method for rendering the options menu
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(optionsBackground, Vector2.Zero, Color.White); // Draw the options menu background at the origin (top-left corner)
        spriteBatch.Draw(Backbutton, backbuttonarea, Color.White); // Draw the options menu background at the origin (top-left corner)
        volumeSlider.Draw(spriteBatch); // Draw the volume slider on the screen
        spriteBatch.End();
    }

    // Update method for handling logic such as slider updates and volume control
    public void Update(float delta)
    {
        MouseState mouseState = Mouse.GetState(); // Get the current mouse state (position, clicks, etc.)
        volumeSlider.Update(delta); // Update the volume slider logic (handles interaction with the slider)

        // Set the volume in ScreenManager based on the slider's current value
        float volume = volumeSlider.Volume; // Get the current volume from the slider
        _screenManager.SetVolume(volume); // Set the updated volume level in the ScreenManager
        if (backbuttonarea.Contains(mouseState.Position) && mouseState.LeftButton == ButtonState.Pressed)
        {
            _screenManager.ChangeScreen(previousScreen);

        }
        // Update the MediaPlayer's volume to match the new volume level
        MediaPlayer.Volume = volume; // Set the volume for any playing music or sound effects
    }
}