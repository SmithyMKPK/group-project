using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace proj
{
    internal class Enemy : GameCharacter, IShootable
    {
        // Enumeration for Enemy States
        public enum ZombieState
        {
            Idle,
            Chasing,
            Attacking
        }
        // FIELDS of this class
        private Texture2D[] attackFrames;
        private Texture2D[] moveFrames;
        private Texture2D[] idleFrames;
        private Circle detectionRange;
        private ZombieState state;
        private double attackingCooldown;
        private bool isAttacking;

        // PROPERTIES of this class
        /// <summary>
        /// The detection range of an enemy.
        /// </summary>
        public Circle DetectionRange
        {
            get { return detectionRange; }
        }
        /// <summary>
        /// The rotation of the enemy.
        /// </summary>
        public float Rotation
        {
            get { return rotation; }
            set { rotation = value; }
        }
        /// <summary>
        /// The current state of the enemy.
        /// </summary>
        public ZombieState State
        {
            get { return state; }
            set { state = value; }
        }
        /// <summary>
        /// Whether the zombie is attacking the player
        /// </summary>
        public bool IsAttacking
        {
            get { return isAttacking; }
            set { isAttacking = value; }
        }
        /// <summary>
        /// The animation manager
        /// </summary>
        public AnimationManager AnimationManager
        {
            get { return animationManager; }
        }
        // CTORS of this class
        public Enemy(Rectangle bounds, Vector2 position, Circle detectionRange,
            Texture2D sprite, Texture2D[] attackFrames, Texture2D[] moveFrames, 
            Texture2D[] idleFrames, bool debugActive, int hitpoints)
            : base(bounds, position, sprite, hitpoints, debugActive)
        {
            // Instantiation mostly handled within its parent class.
            this.attackFrames = attackFrames;
            this.moveFrames = moveFrames;
            this.idleFrames = idleFrames;
            this.detectionRange = detectionRange;
            this.detectionRange = detectionRange;
            state = ZombieState.Idle;
            this.animationManager.SetAnimation(this.idleFrames);
            rotation = 0f;
        }

        // METHODS of this class
        /// <summary>
        /// Deduct health from this enemy after it takes damage.
        /// </summary>
        /// <param name="damage">The amount of incoming damage.</param>
        public override void TakeDamage(float damage)
        {
            HitPoints -= damage;
        }

        public override void Update(GameTime gt)
        {
            base.Update(gt);

            if (!IsDead)
            {
                // Enemies center their detection range on themselves.
                detectionRange.X = Bounds.Center.X;
                detectionRange.Y = Bounds.Center.Y;

                // Also center the bounds on the enemy's position.
                bounds.X = (int)Math.Round(position.X - bounds.Width / 2f);
                bounds.Y = (int)Math.Round(position.Y - bounds.Height / 2f);

                // When the enemy is in the attack state, activate the cooldown.
                if (state == ZombieState.Attacking)
                    AttackingCooldown(gt);
            }
        }
        /// <summary>
        /// Draws the zombies to the screen.
        /// </summary>
        /// <param name="sb">The spritebatch from Game1.</param>
        public override void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            base.Draw(sb, cameraOffset);

            if (!IsDead)
            {
                sb.Draw(
                    animationManager.CurrentFrame,                  // Sprite
                    position + cameraOffset,                        // Where to be drawn (adding cameraOffset for worldspace)
                    null,                                           // Destination rect- null, not needed
                    Color.White,                                    // Color, white. Not changing.
                    rotation,                                       // Rotation- will change if chasing player.
                    new Vector2(                                    
                        animationManager.CurrentFrame.Width / 2f,   
                        animationManager.CurrentFrame.Height / 2f   // Center of the sprite.
                    ),
                    1.0f,                                           // Scale.
                    SpriteEffects.None,                             // Sprite Effects- none needed.
                    0.0f                                            // Layer- also none needed.
                );
            }

            // Call the base draw.
            base.Draw(sb, cameraOffset);

            // Draw its own detection range if debug is active.
            if (this.debugActive)
            {
                Debug_Lib.DebugLib.DrawCircleOutline(sb, detectionRange.Center + cameraOffset, detectionRange.Radius,
                    50, 5, Color.Red);
            }
        }

        /// <summary>
        /// The reaction a member of the interface should take when it's hit by a projectile
        /// </summary>
        /// <param name="projectile">the projectile in question</param>
        public void OnHit(Projectile projectile)
        {
            TakeDamage(projectile.Damage);
            if (state == ZombieState.Idle)
                state = ZombieState.Chasing;
        }
        /// <summary>
        /// Calculates the player's current rotation based on the mouse's position
        /// </summary>
        /// <returns>the angle (in radians) that the player is facing</returns>
        public override float GetRotation(Vector2 target)
        {
            // The center of the player
            Vector2 center = new Vector2(
                bounds.X + bounds.Width / 2f,
                bounds.Y + bounds.Height / 2f);

            // The distance between the mouse and the current bounds
            Vector2 distance = target - center;

            // The angle formed (in radians) between the x-axis & (distance.x,distance.y)
            return (float)Math.Atan2(distance.Y, distance.X);
        }
        /// <summary>
        /// Cooldown for zombie attacks.
        /// </summary>
        /// <param name="gt">GameTime from Game1.</param>
        private void AttackingCooldown(GameTime gt)
        {
            attackingCooldown += gt.ElapsedGameTime.TotalSeconds;

            // 1 is a placeholder; can be changed.
            if (attackingCooldown >= 1.0)
            {
                state = ZombieState.Chasing;
                attackingCooldown -= 1.0;
            }
            else
            {
                state = ZombieState.Attacking;
            }
        }

        /// <summary>
        /// Sets the animation depending on the current state of the zombie
        /// </summary>
        public void SetAnimation()
        {
            switch (this.state)
            {
                case ZombieState.Idle:
                    this.animationManager.SetAnimation(this.idleFrames);
                    break;
                case ZombieState.Chasing:
                    this.animationManager.SetAnimation(this.moveFrames);
                    break;
                case ZombieState.Attacking:
                    this.animationManager.SetAnimation(this.attackFrames, false);
                    break;
            }
        }
    }
}
