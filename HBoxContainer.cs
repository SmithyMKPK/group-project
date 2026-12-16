using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace proj
{
    /// <summary>
    /// A horizontal container for each child element to be placed inside and line up evenly
    /// </summary>
    internal class HBoxContainer : BoxContainer
    {
        // CONSTRUCTORS
        /// <summary>
        /// Accounts for only the spacing of each element. Doesn't need to have any elements
        /// </summary>
        /// <param name="bounds">the box the children will be contained in</param>
        /// <param name="spacing">the distance (in pixels) that each child'll be separated
        /// by</param>
        /// <param name="children">A reference to each of the children the child comes with</param>
        public HBoxContainer(Rectangle bounds, int spacing, List<UIElement> children = null)
            : base(bounds, spacing, children)
        {
        }


        // METHODS
        /// <summary>
        /// Sets the new positions of each child with respect to the size of each child.
        /// </summary>
        protected override void CalculateChildrenPositions()
        {
            base.CalculateChildrenPositions();

            // The iterative position of where the child needs to be in the x-axis
            int currentX = this.bounds.X;

            foreach (UIElement child in this.children)
            {
                // Get the center of the HBoxContainer
                int centerY = this.bounds.Y + (this.bounds.Height - child.Bounds.Height) / 2;

                child.Bounds = new Rectangle(
                    currentX,
                    centerY,
                    child.Bounds.Width,
                    child.Bounds.Height);

                currentX += child.Bounds.Width + this.spacing;
            }
        }
    }
}
