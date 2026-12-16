using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace proj
{
    /// <summary>
    /// Those funny things that allow you to click things
    /// </summary>
    internal class Button : UIElement
    {
        // ENUMS, CONSTS, & EVENTS
        public event Action Pressed;

        // FIELDS
        private Texture2D sprite;
        private SpriteFont font;
        private string text;


        // PROPERTIES
        /// <summary>
        /// Returns/sets the text that can appear on the button
        /// </summary>
        public string Text
        {
            get
            {
                return this.text;
            }
            set
            {
                this.text = value;
            }
        }


        // CONSTRUCTOR
        /// <summary>
        /// Builds the necessary componenets of the button
        /// </summary>
        /// <param name="bounds">the boundaries of the button</param>
        /// <param name="sprite">the texture that the button will take part of</param>
        public Button(Rectangle bounds, Texture2D sprite, SpriteFont font = null, 
            string text = null) 
            : base(bounds)
        {
            this.sprite = sprite;
            this.font = font;
        }


        // METHODS
        /// <summary>
        /// Draws out the button 
        /// </summary>
        /// <param name="sb">a reference to the SpiteBatch object used in G1</param>
        public override void Draw(SpriteBatch sb)
        {
            // Considers drawing the border if debugging is active
            base.Draw(sb);

            // The base drawing of the button
            /*
             * NOTE: Conditional used to ensure that this isn't considered if there's just simply
             * no sprite. This is useful for other button variants.
             */
            if (this.sprite != null)
                sb.Draw(this.sprite,
                    new Vector2(this.bounds.X, this.bounds.Y),
                    null,
                    Color.White);

            // If there's actual text that was set, then add it to the button's center
            if (!string.IsNullOrEmpty(this.text))
            {
                Vector2 textSize = this.font.MeasureString(this.text);
                Vector2 textPosition = new Vector2(
                    this.bounds.X + (this.bounds.Width - textSize.X) / 2,
                    this.bounds.Y + (this.bounds.Height - textSize.Y) / 2
                );

                sb.DrawString(this.font,
                    this.text,
                    textPosition,
                    Color.White);
            }
        }

        /// <summary>
        /// Checks if the button has been pressed
        /// </summary>
        /// <param name="currentMouseState">a reference to the current mouse state</param>
        /// <param name="previousMouseState">a reference to the previous mouse state</param>
        public virtual void CheckIfPressed(MouseState currentMouseState, MouseState previousMouseState)
        {
            /*
             * This method involves two main steps to check:
             *      is the mouse in position of the button?
             *      has the mouse been actually clicked
             * if so, then that means we're golden to click!
             */
            if (this.bounds.Contains(currentMouseState.Position))
            {
                if (currentMouseState.LeftButton == ButtonState.Pressed &&
                    previousMouseState.LeftButton == ButtonState.Released)
                {
                    this.Pressed.Invoke();
                }
            }
        }
    }
}
