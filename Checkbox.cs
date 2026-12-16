using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace proj
{
    /// <summary>
    /// A togglable button
    /// </summary>
    internal class Checkbox : Button
    {
        // ENUMS, CONSTS, & EVENTS
        public event Action<bool> Toggled;

        // FIELDS
        bool isToggledOn;
        Texture2D toggledOnTexture;
        Texture2D toggledOffTexture;


        // CONSTRUCTOR
        /// <summary>
        /// Considers all of the aspects that make up a button
        /// </summary>
        /// <param name="bounds">the boundaries of the button</param>
        /// <param name="isInitToggledOn">is the checkbox initially on?</param>
        /// <param name="toggledOnTexture">the texture of the checkbox for when it's on</param>
        /// <param name="toggledOffTexture">the texture of the checkbox for when it's off</param>
        public Checkbox(Rectangle bounds, bool isInitToggledOn, Texture2D toggledOnTexture, 
            Texture2D toggledOffTexture)
            : base(bounds, null)
        {
            this.isToggledOn = isInitToggledOn;
            this.toggledOnTexture = toggledOnTexture;
            this.toggledOffTexture = toggledOffTexture;
        }


        // METHODS
        /// <summary>
        /// Overrideen draw--draws the box depending on whether it's toggled on or off
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object from G1</param>
        public override void Draw(SpriteBatch sb)
        {
            base.Draw(sb);

            if (this.isToggledOn)
            {
                sb.Draw(this.toggledOnTexture,
                    new Vector2(this.bounds.X, this.bounds.Y),
                    null,
                    Color.White);
            }
            else
            {
                sb.Draw(this.toggledOffTexture,
                    new Vector2(this.bounds.X, this.bounds.Y),
                    null,
                    Color.White);
            }
        }

        /// <summary>
        /// Checks if the checkbox has been pressed
        /// </summary>
        /// <param name="currentMouseState">a reference to the current mouse state</param>
        /// <param name="previousMouseState">a reference to the previous mouse state</param>
        public override void CheckIfPressed(MouseState currentMouseState, MouseState previousMouseState)
        {
            /*
             * This method involves two main steps to check:
             *      is the mouse in position of the checkbox?
             *      has the mouse been actually clicked
             * if so, then that means we're golden to click!
             */
            if (this.bounds.Contains(currentMouseState.Position))
            {
                if (currentMouseState.LeftButton == ButtonState.Pressed &&
                    previousMouseState.LeftButton == ButtonState.Released)
                {
                    this.isToggledOn = !this.isToggledOn;
                    this.Toggled.Invoke(this.isToggledOn);
                }
            }
        }
    }
}
