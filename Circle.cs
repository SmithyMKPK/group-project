using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace proj
{
    internal class Circle
    {
        // FIELDS of this class
        private Vector2 center;
        private float radius;

        // PROPERTIES of this class
        /// <summary>
        /// The center of the circle.
        /// </summary>
        public Vector2 Center
        {
            get { return center; }
            set { center = value; }
        }
        /// <summary>
        /// The x-value of the circle's center.
        /// </summary>
        public float X
        {
            get { return center.X; }
            set { center.X = value; }
        }
        /// <summary>
        /// The y-value of the circle's center.
        /// </summary>
        public float Y
        {
            get { return center.Y; }
            set { center.Y = value; }
        }
        /// <summary>
        /// The distance from the center of the circle to the edge.
        /// </summary>
        public float Radius
        {
            get { return radius; }
            set { radius = value; }
        }

        // CTORs of this class
        public Circle(int x, int y, float radius)
        {
            center = new Vector2(x, y);
            this.radius = radius;
        }

        // METHODS of this class
        /// <summary>
        /// Intersecion of a circle with rectangles.
        /// </summary>
        /// <param name="rect">The rectangle being checked.</param>
        /// <returns>True if a collision is detected; false otherwise.</returns>
        public bool IntersectsWith(Rectangle rect)
        {
            float closestX = Math.Clamp(X, rect.Left, rect.Right);
            float closestY = Math.Clamp(Y, rect.Top, rect.Bottom);
            float distanceX = X - closestX;
            float distanceY = Y - closestY;
            return (distanceX * distanceX) + (distanceY * distanceY)
                <= Math.Pow(radius, 2);
        }
    }
}
