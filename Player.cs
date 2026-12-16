using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using System;
using System.Collections.Generic;

namespace proj
{
    /// <summary>
    /// The guy who's playing the game, in physical form
    /// </summary>
    internal class Player : GameCharacter
    {
        // ENUMS, CONSTANTS, & EVENTS
        /// <summary>
        /// Each of the states the player can take. Used to manage the state machine
        /// <remarks>In the future, this'll also be the guidelines to drawing the animations
        /// for the player</remarks>
        /// </summary>
        private enum PlayerMovementState
        {
            Move,
            Idle
        }

        /// <summary>
        /// Invoked when the player makes any shots
        /// </summary>
        public event Action<float, Vector2, ItemType, bool> ShotFired;


        // FIELDS
        private PlayerMovementState currentPlayerState;
        private ItemType playerItem; //Stores the weapon the player is currently holding
                                     //Also determines the state for shooting logic.
        private Dictionary<string, Texture2D[]> moveFrames;
        private Dictionary<string, Texture2D[]> idleFrames;
        private Dictionary<string, Texture2D[]> shootFrames;
        private double shootingCooldown;
        private double pickingUpCooldown;
        private bool isShooting;

        // PROPERTIES 
        public ItemType PlayerItem
        { get { return playerItem; } set { playerItem = value; } }
        public float Rotation
        { get { return rotation; } }

        // CONSTRUCTOR
        /// <summary>
        /// Accounts for each aspect of the player
        /// </summary>
        /// <param name="bounds">the hitbox of the player</param>
        /// <param name="position">the position of the player</param>
        /// <param name="sprite">(should be null for the player) the sprite of an object</param>
        /// <param name="debugActive">whether the player is in debug mode</param>
        /// <param name="hitpoints">the number of hits it takes before the player dies</param>
        /// <param name="moveFrames">a reference to each of the movement frames the player has 
        /// for each gun</param>
        /// <param name="idleFrames">a reference to each of the idle frames the player has 
        /// for each gun</param>
        /// <param name="shootFrames">a reference to each of the shooting frames the player has 
        /// for each gun</param>
        public Player(Rectangle bounds, Vector2 position, Texture2D sprite, bool debugActive,
            int hitpoints, Dictionary<string, Texture2D[]> moveFrames,
            Dictionary<string, Texture2D[]> idleFrames, Dictionary<string, Texture2D[]> shootFrames)
            : base(bounds, position, sprite, hitpoints, debugActive)
        {
            // Sprite initialization
            this.moveFrames = moveFrames;
            this.idleFrames = idleFrames;
            this.shootFrames = shootFrames;

            // Animation & State Machine initialization
            this.currentPlayerState = PlayerMovementState.Idle;
            this.playerItem = ItemType.Handgun;
            this.animationManager.SetAnimation(GetGunAnimation());
            this.bounds.X = (int)Math.Round(this.position.X);
            this.bounds.Y = (int)Math.Round(this.position.Y);
            this.isShooting = false;

            // Gun mechanics initialization
            this.rotation = 0.0f;
            this.shootingCooldown = 0.5;
            this.pickingUpCooldown = 0.0;

            // Debug mode initialization 
            if (debugActive)
            {
                this.hitpoints = int.MaxValue;
            }
        }


        // METHODS
        /// <summary>
        /// Applies the player's movement state machine and checks for shooting
        /// </summary>
        /// <param name="gt">a reference to the GameTime object used in Game1</param>
        public void Update(GameTime gt, Vector2 cameraOffset, TileMap currentMap)
        {
            base.Update(gt);

            /*
             * Because the base update method updates the animation manager, the shooting 
             * check needs to be right after it.
             */
            if (this.isShooting && this.animationManager.IsAnimationFinished)
            {
                this.isShooting = false;
            }

            // Next, get the states of the keyboard while setting the rotation
            KeyboardState currentKeyboardState = Keyboard.GetState();
            MouseState currentMouseState = Mouse.GetState();
            Vector2 currMousePosition = currentMouseState.Position.ToVector2() - cameraOffset;

            this.rotation = GetRotation(currMousePosition);

            // Next, check for input
            bool isMoving =
                currentKeyboardState.IsKeyDown(Keys.W)  ||
                currentKeyboardState.IsKeyDown(Keys.A)  ||
                currentKeyboardState.IsKeyDown(Keys.S)  ||
                currentKeyboardState.IsKeyDown(Keys.D);

            /*
             * Before considering shooting and picking up items, the cooldowns need to be 
             * deiterated
             */
            IterateShootingCooldown(gt);
            IteratePickingUpCooldown(gt);

            // Checks for shooting
            if (currentMouseState.LeftButton == ButtonState.Pressed &&
                CanShoot())
            {
                this.isShooting = true;
                this.animationManager.SetAnimation(GetGunAnimation(true), false);
                this.ShotFired.Invoke(
                    this.rotation,
                    this.position,
                    this.playerItem,
                    this.debugActive);
            }

            switch (this.currentPlayerState)
            {
                /*
                * Nothing needs to occur physics-wise for the idle state other than 
                * transition checks
                */
                case (PlayerMovementState.Idle):
                    if (isMoving)
                    {
                        this.currentPlayerState = PlayerMovementState.Move;

                        // Ensures not to change the shooting animation when the player is moving
                        if (!this.isShooting)
                        {
                            this.animationManager.SetAnimation(GetGunAnimation());
                        }
                    }
                    break;
                case (PlayerMovementState.Move):
                    /* 
                    * Using an if-else statement here was a way to kill two birds with one stone,
                    * effectively being able to simply conclude in the else-statement that the 
                    * player isn't moving.
                    */
                    if (isMoving)
                    {
                        // Update the movement of the player based on their movement direction
                        Vector2 direction = GetMovementDirection(currentKeyboardState);
                        /*
                         * NOTE: Delta time is calculated due to the player trying to be moved in pixels per
                         * second rather than pixels per frame.
                         */
                        float deltaTime = (float)gt.ElapsedGameTime.TotalSeconds;

                        /*
                         * Normalization always ensures the movement vector has a length of 1, 
                         * preventing diagonal movement (for example, up and right) being faster 
                         * than a single direction.
                         */
                        if (direction != Vector2.Zero)
                        {
                            direction.Normalize();
                        }

                        /*
                         * Moves the position to represent that of the new position and clamp it to 
                         * the worlds borders. Afterwards, resolve the movement by testing 
                         * the individual axis against the tiles
                         */
                        Vector2 movement = direction * BaseMovementScalar * deltaTime;
                        this.position.X += movement.X;
                        this.position.X = MathHelper.Clamp(position.X, 0,
                            currentMap.LengthInPixels - bounds.Width / 2f);
                        bounds.X = (int)Math.Round(position.X - bounds.Width / 2f);
                        TileCollisionLogic(currentMap, 'x');

                        this.position.Y += movement.Y;
                        this.position.Y = MathHelper.Clamp(position.Y, 0, 
                            currentMap.WidthInPixels - bounds.Height / 2f);
                        bounds.Y = (int)Math.Round(position.Y - bounds.Height / 2f);
                        TileCollisionLogic(currentMap, 'y');
                    }
                    else
                    {
                        this.currentPlayerState = PlayerMovementState.Idle;

                        // Ensures not to change the shooting animation when the player is idling
                        if (!this.isShooting)
                        {
                            this.animationManager.SetAnimation(GetGunAnimation());
                        }
                    }
                    break;
            }

            // Center bounds on the position of the player.
            bounds.X = (int)Math.Round(position.X - bounds.Width / 2f);
            bounds.Y = (int)Math.Round(position.Y - bounds.Height / 2f);
        }

        public override void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            base.Draw(sb, cameraOffset);

            sb.Draw(
                this.animationManager.CurrentFrame,             // The texture to be drawn
                new Rectangle(                                  // The rectangle of where the texture will be drawn at
                    (int)(position.X + cameraOffset.X + 5),
                    (int)(position.Y + cameraOffset.Y - 5),
                    250, 
                    250),                     
                this.animationManager.CurrentFrame.Bounds,      // The rectangle of where the texture will be drawn at wrt the sprite
                Color.White,                                    // The color of the sprite (always white)
                this.rotation,                                  // The rotation of the sprite, in radians
                new Vector2(                                    // The origin of where this rotation occurs (which should always be the center of bounds)
                    this.bounds.Width / 2, 
                    this.bounds.Height / 2
                    ),
                SpriteEffects.None,                             // Any active SpriteEffects (shouldn't ever be any)
                0.0f                                            // Drawing layer
                );

            // Call the base draw.
            base.Draw(sb, cameraOffset);
        }

        /// <summary>
        /// The logic behind taking damage for the player
        /// </summary>
        /// <param name="damage">the amount of damage that was dealt to the player</param>
        public override void TakeDamage(float damage)
        {
            this.HitPoints -= damage;
        }

        /// <summary>
        /// Calculates the player's current rotation based on the mouse's position
        /// </summary>
        /// <returns>the angle (in radians) that the player is facing</returns>
        public override float GetRotation(Vector2 target)
        {
            // The center of the player
            Vector2 playerCenter = this.position;

            // The distance between the target and the current bounds
            Vector2 distance = target - playerCenter;

            // The angle formed (in radians) between the x-axis & (distance.x,distance.y)
            return (float)Math.Atan2(distance.Y, distance.X);
        }

        /// <summary>
        /// Iterates the cooldown between picking up a weapon
        /// </summary>
        /// <param name="gt">a reference to the GameTime object game1 utilizes</param>
        private void IterateShootingCooldown(GameTime gt)
        {
            this.shootingCooldown -= gt.ElapsedGameTime.TotalSeconds;
        }

        /// <summary>
        /// Deiterates the cooldown between picking up weapons
        /// </summary>
        /// <param name="gt">a reference to the GameTime object game1 utilizes</param>
        private void IteratePickingUpCooldown(GameTime gt)
        {
            this.pickingUpCooldown -= gt.ElapsedGameTime.TotalSeconds;
        }

        /// <summary>
        /// Determines whether the player can pick up an item
        /// </summary>
        /// <returns>whether a player can pick up an item</returns>
        public bool CanPickUp()
        {
            if (this.pickingUpCooldown <= 0)
            {
                this.pickingUpCooldown = 1.5;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether the player can shoot their gun between shots
        /// </summary>
        /// <returns>whether the player can shoot their gun</returns>
        private bool CanShoot()
        {
            if (this.shootingCooldown <= 0)
            {
                // The current gun determines the cooldown of the weapon
                switch (this.playerItem)
                {
                    case ItemType.Handgun:
                        this.shootingCooldown = 1f;
                        break;
                    case ItemType.Rifle:
                        this.shootingCooldown = 0.5;
                        break;
                    case ItemType.Shotgun:
                        this.shootingCooldown = 1.5;
                        break;
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Uses a player's current keys pressed to get a non-normalized vector
        /// </summary>
        /// <returns>a vector representing the player's movement in the given frame</returns>
        private Vector2 GetMovementDirection(KeyboardState keyboardState)
        {
            int xDirection = 0;
            int yDirection = 0;

            // Use the keyboard state to add/subtract the general direction the player is moving.
            if (keyboardState.IsKeyDown(Keys.D))
            {
                xDirection++;
            }
            if (keyboardState.IsKeyDown(Keys.A))
            {
                xDirection--;
            }
            if (keyboardState.IsKeyDown(Keys.W))
            {
                yDirection--;
            }
            if (keyboardState.IsKeyDown(Keys.S))
            {
                yDirection++;
            }

            return new Vector2(xDirection, yDirection);
        }

        /// <summary>
        /// Gets the gun animation to play based on the player's current state
        /// </summary>
        /// <param name="isShooting">the default case that can't be accounted for direction through
        /// PlayerState--whether the player is shooting</param>
        /// <returns>the animation for the respective gun the player has</returns>
        private Texture2D[] GetGunAnimation(bool isShooting = false)
        {
            /*
             * This method requires two moving parts
             *      get the gun the player has equipped
             *      get the player's state
             */
            string currentGun = this.playerItem.ToString().ToLower();

            // First, check the default case: if the player is shooting, to play that animation
            if (isShooting)
            {
                return this.shootFrames[currentGun];
            }

            // Next, check the given player state to determine the animation
            switch (this.currentPlayerState)
            {
                case PlayerMovementState.Move:
                    return this.moveFrames[currentGun];
                case PlayerMovementState.Idle:
                    return this.idleFrames[currentGun];
            }

            // If none occurred, return null--as there is likely a class/inheritance/syntax problem
            return null!;
        }
    }
}
