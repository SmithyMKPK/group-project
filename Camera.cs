using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace proj
{
    /// <summary>
    /// The thingy that "follows" a specific target
    /// </summary>
    internal class Camera
    {
        // FIELDS
        private Vector2 position;

        
        // PROPERTIES
        public Vector2 Postiion
        {
            get
            {
                return this.position;
            }
        }
        

        // CONSTRUCTOR
        /// <summary>
        /// Builds the camera
        /// </summary>
        /// <param name="initPosition">the position of where the camera'll start</param>
        public Camera(Vector2 initPosition)
        {
            this.position = initPosition;
        }


        // METHODS
        /// <summary>
        /// Latches onto a specific target
        /// </summary>
        /// <param name="target">the GameCharacter in question</param>
        /// <param name="screenSize">the size of the screen in pixels</param>
        /// <param name="worldSize">the size of the world in pixels</param>
        public void FollowTarget(GameCharacter target, Vector2 screenSize, Vector2 worldSize)
        {
            Vector2 newPosition = target.Position;

            /*
             * Clamping assists in making sure that the camera can never go outside of the bounds
             * of the world map
             */
            newPosition.X = MathHelper.Clamp(
                newPosition.X,
                screenSize.X / 2f,
                worldSize.X - screenSize.X / 2f
                );

            newPosition.Y = MathHelper.Clamp(
                newPosition.Y,
                screenSize.Y / 2f,
                worldSize.Y - screenSize.Y / 2f);

            this.position = newPosition;
        }
    }
}
