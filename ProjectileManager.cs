using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace proj
{
    /// <summary>
    /// Handles the creation, destruction, drawing, and updating of all active projectiles
    /// </summary>
    internal class ProjectileManager
    {
        // FIELDS
        private List<Projectile> activeProjectiles;
        private Texture2D bulletTexture;
        private List<IShootable> shootables;

        public event Action<Projectile, Enemy> EnemyHit;

        // CONSTRUCTOR
        /// <summary>
        /// Builds the ProjectileManager class
        /// </summary>
        /// <param name="player">a reference to the player, to subscribe its shooting event</param>
        /// <param name="bulletTexture">a reference to the texture of the bullet so the manager can
        /// create it</param>
        public ProjectileManager(Player player, Texture2D bulletTexture, 
            List<IShootable> initShootables)
        {
            this.activeProjectiles = new List<Projectile>();
            this.bulletTexture = bulletTexture;
            this.shootables = initShootables;

            player.ShotFired += OnProjectileFired;
        }


        // METHODS
        /// <summary>
        /// Acts on a projectile getting fired
        /// </summary>
        /// <param name="currRotation">the direction the projectile needs to travel in</param>
        /// <param name="initPosition"></param>
        /// <param name="type">the kind of bullet that's being fired</param>
        private void OnProjectileFired(float currRotation, Vector2 initPosition, ItemType type,
            bool debugActive)
        {
            Projectile newProjectile = new Projectile(
                new Rectangle(
                    (int)initPosition.X,
                    (int)initPosition.Y,
                    this.bulletTexture.Width * 2,
                    this.bulletTexture.Height * 2),
                initPosition,
                this.bulletTexture,
                currRotation,
                type,
                debugActive);
            /*
             * Ensures that the projectile is connected with all of its events and has a reference
             * in the manager
             */
            this.activeProjectiles.Add(newProjectile);
        }

        /// <summary>
        /// Each frame, update each active projectile that's on screen
        /// </summary>
        /// <param name="gt">a reference to the GameTime object used in Game1</param>
        /// <param name="activeObjects">a reference to each of the objects the world has</param>
        public void Update(GameTime gt)
        {
            for (int i = this.activeProjectiles.Count - 1; i >= 0; i--)
            {
                this.activeProjectiles[i].Update(gt);
            }
            CheckCollisions();
        }

        /// <summary>
        /// Each frame, updates each of the projectile's positions that's on screen
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object used in Game1</param>
        public void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            for (int i = this.activeProjectiles.Count - 1; i >= 0; i--)
            {
                this.activeProjectiles[i].Draw(sb, cameraOffset);
            }
        }

        /// <summary>
        /// Iterates through each active project and projectile to check for collisions
        /// </summary>
        private void CheckCollisions()
        {
            for (int i = activeProjectiles.Count - 1; i >= 0; i--)
            {
                Projectile projectile = this.activeProjectiles[i];

                for (int j = shootables.Count - 1; j >= 0; j--)
                {
                    if (shootables[j] is Enemy)
                    {
                        // Parse the shootable to an enemy
                        Enemy target = (Enemy)shootables[j];

                        // Now make sure that we've actually collided with an enemy
                        if (target.Bounds.Intersects(activeProjectiles[i].Bounds))
                        {
                            // Invoke an event in the case of a hit, sending the
                            // projectile and specific enemy over to the CharacterManager
                            EnemyHit.Invoke(this.activeProjectiles[i],
                                (Enemy)shootables[j]);
                            // Finally, remove the projectile from the active projectiles list
                            activeProjectiles.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removes a shootable in the case that it no longer exists.
        /// </summary>
        /// <param name="shootable">The shootable being removed.</param>
        public void RemoveShootable(IShootable shootable)
        {
            shootables.Remove(shootable);
        }
    }
}
