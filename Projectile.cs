using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace proj
{
    /// <summary>
    /// Those funny little thingies that come out of guns
    /// </summary>
    internal class Projectile : GameObject
    {
        // CONSTANTS, ENUMS, & EVENTS
        /// <summary>
        /// Marks the speed that a projectile will fly
        /// </summary>
        private const float ProjectileSpeed = 8500;

        // FIELDS
        private Vector2 currDirection;
        private float currRotation;
        private float damage;

        // PROPERTIES
        
        public float Damage
        {
            get { return damage; }
        }

        // CONSTRUCTOR
        /// <summary>
        /// Accounts for the type of projectile and everything else a GameItem inherits
        /// </summary>
        /// <param name="bounds">the hitbox for the projectile</param>
        /// <param name="sprite">the sprite for the projectile</param>
        /// <param name="debugActive">whether debug mode is active</param>
        public Projectile(Rectangle bounds, Vector2 position, Texture2D sprite, 
            float currRotation, ItemType bulletType, bool debugActive)
                : base(bounds, position, sprite, debugActive)
        {
            // Uses the player's direction once it shot to get that rotation
            this.currRotation = currRotation;

            switch (bulletType)
            {
                case ItemType.Handgun:
                    this.damage = 1f;
                    break;
                case ItemType.Rifle:
                    this.damage = 0.5f;
                    break;
                case ItemType.Shotgun:
                    this.damage = 2f;
                    break;
            }

            // Creates a straight, infinite line given the rotation
            this.currDirection = new Vector2(
                (float)Math.Cos(currRotation), 
                (float)Math.Sin(currRotation));
        }


        // METHODS
        /// <summary>
        /// Draws the sprite at it's given position while it's being shot
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object used in Game1</param>
        public override void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {

            sb.Draw(
                this.sprite,                                    // The texture to be drawn
                new Rectangle(
                    (int)Math.Round(this.Position.X + cameraOffset.X),
                    (int)Math.Round(this.Position.Y + cameraOffset.Y),
                    this.bounds.Width,
                    this.bounds.Height),
                this.sprite.Bounds,                             // The rectangle of where the texture will be drawn at wrt the sprite
                Color.White,                                    // The color of the sprite (always white)
                this.currRotation,                              // The rotation of the sprite, in radians
                new Vector2(                                    // The origin of where this rotation occurs
                    this.bounds.Width / 2,
                    this.bounds.Height / 2
                    ),
                SpriteEffects.None,                             // Any active SpriteEffects (shouldn't ever be any)
                0.0f                                            // Drawing layer
                );

            base.Draw(sb, cameraOffset);
        }

        /// <summary>
        /// Moves the projectile while it's in motion
        /// </summary>
        /// <param name="gt">a reference to the GameTime object used in Game1</param>
        public override void Update(GameTime gt)
        {
            float deltaTime = (float)gt.ElapsedGameTime.TotalSeconds;

            // Updates the position of the projectile
            position.X += (int)(currDirection.X * ProjectileSpeed * deltaTime);
            position.Y += (int)(currDirection.Y * ProjectileSpeed * deltaTime);

            // Center its hitbox on itself
            bounds.X = (int)Math.Round(position.X - bounds.Width / 2f);
            bounds.Y = (int)Math.Round(position.Y - bounds.Height / 2f);
        }
    }
}
