using Debug_Lib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace proj
{
    /// <summary>
    /// Base class for all elements involved with UI
    /// </summary>
    internal abstract class UIElement
    {
        // FIELDS
        protected Rectangle bounds;
        private bool debugActive;

        // CONSTRUCTOR
        /// <summary>
        /// At base, all that's needed to be considered is the boundaries of the element
        /// </summary>
        /// <param name="bounds">the rectangle that encompasses the element</param>
        protected UIElement(Rectangle bounds)
        {
            this.bounds = bounds;
            this.debugActive = false;
        }


        // PROPERTIES
        /// <summary>
        /// Gets/sets the boundaries of the UI element in question
        /// </summary>
        public Rectangle Bounds
        {
            get
            {
                return this.bounds;
            }
            set
            {
                this.bounds = value;
            }
        }

        /// <summary>
        /// Gets/sets the determination of whether debug mode is active
        /// </summary>
        public bool DebugActive
        {
            get
            {
                return this.debugActive;
            }
            set
            {
                this.debugActive = value;
            }
        }


        // METHODS
        /// <summary>
        /// If debugging is active, then creates the boundaries around it
        /// </summary>
        /// <param name="sb">the SpriteBatch object from G1</param>
        public virtual void Draw(SpriteBatch sb)
        {
            if (this.debugActive)
                DebugLib.DrawRectOutline(sb, this.bounds, 3.0f, Color.White);
        }
    }
}
