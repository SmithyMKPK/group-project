using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Debug_Lib;
using Microsoft.Xna.Framework.Input;
using System.Reflection.Metadata.Ecma335;

namespace proj
{
    /// <summary>
    /// The base object for each character & item in the game
    /// </summary>
    internal abstract class GameObject
    {
        // FIELDS
        protected Rectangle bounds;
        protected Texture2D sprite;
        protected Vector2 position;
        protected bool debugActive;


        // PROPERTIES
        /// <summary>
        /// Returns the bounds of an object.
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
        /// The position of a GameObject.
        /// </summary>
        public Vector2 Position
        {
            get { return position; }
            set { position = value; }
        }


        // CONSTRUCTORS
        /* 
         * As of 4/1, I don't know entirely how we might load the constructor (already 
         * have a rect or not, so I chose to have both)
         */
        /// <summary>
        /// Allows for the construction of a GameObject with a rectangle
        /// </summary>
        /// <param name="bounds">the rectangle that represents the object's hitbox</param>
        /// <param name="sprite">a reference to the sprite / sprite sheet a character will
        /// take</param>
        /// <param name="debugActive">whether debug mode is active for the GameObject</param>
        /// <param name="position">the position of the center of the object</param>
        public GameObject(Rectangle bounds, Vector2 position, Texture2D sprite, bool debugActive)
        {
            this.bounds = bounds;
            this.position = position;
            this.sprite = sprite;
            this.debugActive = debugActive;
        }


        // METHODS
        /// <summary>
        /// Provides the base actions that should occur with any GameObject drawing-wise
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object Game1 utilizes</param>
        public virtual void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            if (this.debugActive)
                DebugLib.DrawRectOutline(sb, new Rectangle
                    ((int)(bounds.X + cameraOffset.X), (int)(bounds.Y + cameraOffset.Y), bounds.Width, bounds.Height), 3.0f, Color.White);
        }

        /// <summary>
        /// Provides the base actions that should occur with any GameObject physics-wise
        /// </summary>
        /// <param name="gt">a reference to the GamTime object Game1 utilizes</param>
        public virtual void Update(GameTime gt)
        {
            /*
             * Same applies for this one. No clue whether any Update() method would have anything
             * here just yet at the base level.
             */
        }

        /// <summary>
        /// The things that must occur with any GameObject when it comes to collision
        /// </summary>
        /// <param name="go">The game object being checked against.</param>
        public virtual void CollisionLogic(GameObject go)
        {

        }
    }
}
