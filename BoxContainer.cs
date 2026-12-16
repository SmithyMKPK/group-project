using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace proj
{
    /// <summary>
    /// A special data structure that allows children to be stored and drawn inside of it
    /// </summary>
    abstract class BoxContainer : UIElement
    {
        // FIELDS
        protected List<UIElement> children;
        protected int spacing;

        // PROPERTIES
        /// <summary>
        /// Returns an array of the children the container has
        /// </summary>
        public UIElement[] Children
        {
            get
            {
                UIElement[] returnableChildren = new UIElement[this.children.Count];

                for (int i = 0; i < this.children.Count; i++)
                {
                    returnableChildren[i] = this.children[i];
                }

                return returnableChildren;
            }
        }

        /// <summary>
        /// Returns/sets the spacing (in pixels) that each child will have
        /// </summary>
        public int Spacing
        {
            get
            {
                return this.spacing;
            }
            set
            {
                this.spacing = value;
            }
        }


        // CONSTRUCTORS
        /// <summary>
        /// Accounts for only the spacing of each element. Doesn't need to have any elements
        /// </summary>
        /// <param name="bounds">the box the children will be contained in</param>
        /// <param name="spacing">the distance (in pixels) that each child'll be separated
        /// by</param>
        /// <param name="children">A reference to each of the children the child comes with</param>
        public BoxContainer(Rectangle bounds, int spacing, List<UIElement> children = null)
            : base(bounds)
        {
            this.spacing = spacing;
            this.children = children;
            CalculateChildrenPositions();
        }


        // METHODS
        /// <summary>
        /// Draws each child that's apart of the container
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object used in G1</param>
        public override void Draw(SpriteBatch sb)
        {
            base.Draw(sb);

            foreach (UIElement uiElement in this.children)
            {
                uiElement.Draw(sb);
            }
        }

        /// <summary>
        /// Adds a single child to the list of children and considers their new positions
        /// </summary>
        /// <param name="child">the child in question to be added</param>
        public void AddChild(UIElement child)
        {
            this.children.Add(child);
            CalculateChildrenPositions();
        }

        /// <summary>
        /// Sets the new positions of each child with respect to the size of each child.
        /// </summary>
        protected virtual void CalculateChildrenPositions()
        {
            // First, if there aren't any children to consider, then this method is useless.
            if (this.children == null || this.children.Count == 0)
            {
                return;
            }

            /*
             * Next, checks if the container is the right size to handle all of the children and 
             * height.
             */
            int requiredHeight = GetRequiredHeight();
            int requiredWidth = GetRequiredWidth();

            // Do we need to increase the height of the container??
            if (requiredHeight > this.bounds.Height)
            {
                this.bounds = new Rectangle(
                    this.bounds.X,
                    this.bounds.Y,
                    this.bounds.Width,
                    requiredHeight);
            }
            // Do we need to increase the width of the container?
            if (requiredWidth > this.bounds.Width)
            {
                this.bounds = new Rectangle(
                    this.bounds.X,
                    this.bounds.Y,
                    requiredWidth,
                    this.bounds.Height);
            }
        }

        /// <summary>
        /// Helper to get the necessary size for the container to hold all of the children
        /// </summary>
        /// <returns>the required height the VBoxContainer needs to have in order for 
        /// all of the children to fit</returns>
        private int GetRequiredHeight()
        {
            int totalHeight = 0;

            /*
             * Iterate through each child, simulating the expected necessary height
             * of the container.
             */
            for (int i = 0; i < this.children.Count; i++)
            {
                totalHeight += this.children[i].Bounds.Height;

                if (i < this.children.Count - 1)
                    totalHeight += this.spacing;
            }

            return totalHeight;
        }

        /// <summary>
        /// Helper to get the necessary size for the container to hold all of the children
        /// </summary>
        /// <returns>the required width the VBoxContainer needs to have in order for 
        /// all of the children to fit</returns>
        private int GetRequiredWidth()
        {
            int totalWidth = 0;

            /*
             * Iterate through each child, simulating the expected necessary width
             * of the container.
             */
            for (int i = 0; i < this.children.Count; i++)
            {
                totalWidth += this.children[i].Bounds.Width;

                if (i < this.children.Count - 1)
                    totalWidth += this.spacing;
            }

            return totalWidth;
        }
    }
}
