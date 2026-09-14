using Microsoft.Xna.Framework.Graphics;

namespace Faster_Game.screens
{


    // Interface defining the contract for screen functionality in the game.
    public interface iScreen
    {
        // Method to update the screen state.
        // delta: The time since the last update, used for movement which moves frame by frame.
        void Update(float delta);

        // Method to draw the screen content.
        // spriteBatch: The SpriteBatch used for drawing 2D graphics.
        void Draw(SpriteBatch spriteBatch);
    }
}
