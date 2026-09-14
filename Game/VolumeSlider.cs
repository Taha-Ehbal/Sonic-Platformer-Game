using Microsoft.Xna.Framework.Input; // Import input handling
using Microsoft.Xna.Framework; // Import main framework
using Microsoft.Xna.Framework.Graphics;
using System;
using Faster_Game;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media; // Import graphics framework

// Class to handle volume control using a slider
public class VolumeSlider
{
    private Texture2D trackTexture; // This is the image of a line for a volume slider
    private Texture2D knobTexture; // This is the knob for the slider to adjust volume
    private Rectangle sliderArea; // This is a rectangle that encompasses the slider
    private float volume; // This is the volume between 0 and 1
    Rectangle backbuttonarea = new Rectangle(30, 30, 60, 60);
    public float Volume => volume; // This sets volume as read-only

    // Constructor to initialize the volume slider
    public VolumeSlider(Texture2D track, Texture2D knob, Rectangle sliderArea, float initialVolume, 
        ContentManager content, ScreenManager screenManager)
    {
        trackTexture = track; // Assign the track texture
        knobTexture = knob; // Assign the knob texture
        this.sliderArea = sliderArea; // Set the slider area
        volume = MathHelper.Clamp(initialVolume, 0.0f, 1.0f); // Set and clamp the initial volume
    }

    // Method to update the volume based on mouse input
    public void Update(float delta)
    {
        MouseState mouseState = Mouse.GetState(); // Get the current state of the mouse
        // Check if the mouse is within the slider area and the left button is pressed
        if (sliderArea.Contains(mouseState.Position) && mouseState.LeftButton == ButtonState.Pressed)
        {
            // Calculate volume based on mouse position within the slider area
            volume = (mouseState.X - sliderArea.X) / (float)sliderArea.Width; // Calculate new volume
            volume = MathHelper.Clamp(volume, 0.0f, 1.0f); // Ensure volume stays within bounds
        }
        
    }

    // Method to draw the volume slider
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(trackTexture, sliderArea, Color.Blue); // Draw track
        // Set the desired size for the knob
        int knobWidth = 60; // Kbob width
        int knobHeight = 60; // Knob height
        // Calculate the knob's position based on volume
        int knobX = sliderArea.X + (int)(volume * sliderArea.Width) - (knobWidth / 2); // Center the knob
        int knobY = sliderArea.Y + (sliderArea.Height - knobHeight) / 2; // Center vertically within the slider area
        Rectangle knobPosition = new Rectangle(knobX, knobY, knobWidth, knobHeight); // Define knob position
        spriteBatch.Draw(knobTexture, knobPosition, Color.Black); // Draw knob
    }
}
