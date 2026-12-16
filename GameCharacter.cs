using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;
using System.Reflection.Metadata.Ecma335;

namespace proj
{
    /// <summary>
    /// A character in the game with movement and health capabilities.
    /// </summary>
    internal abstract class GameCharacter : GameObject
    {
        // FIELDS of this class
        protected float hitpoints;
        protected AnimationManager animationManager;
        protected float rotation;
        protected Vector2 previousPosition;

        /// <summary>
        /// The amount a character moves in a given direction. Can be altered if need be.
        /// </summary>
        protected const int BaseMovementScalar = 500;

        // private WeaponType weapon;

        // PROPERTIES of this class
        /// <summary>
        /// The current hitpoints of character.
        /// </summary>
        public float HitPoints
        {
            get { return hitpoints; }
            set { hitpoints = value; }
        }
        /// <summary>
        /// If the character is dead or not, determined by count of hitpoints.
        /// </summary>
        public bool IsDead
        {
            get { return hitpoints <= 0; }
        }

        // CTORS of this class
        /// <summary>
        /// Instantiation of a new GameCharacter class.
        /// </summary>
        /// <param name="bounds">The rectangle that represents the object's hitbox.</param>
        /// <param name="sprite">A reference to the sprite / sprite sheet a character will take.</param>
        /// <param name="loadCharacter">The character that comes with a character as it's loaded in via file IO.</param>
        /// <param name="hitpoints">The number of hitpoints that a character spawns with.</param>
        /// <param name="baseFPS">The FPS the character's aniamtion'll be at the start</param>
        /// <param name="debugActive">Whether debug mode is active for the character</param>
        public GameCharacter(Rectangle bounds, Vector2 position, Texture2D sprite, 
            float hitpoints, bool debugActive, float baseFPS = 10)
            : base(bounds, position, sprite, debugActive)
        {
            this.hitpoints = hitpoints;
            this.animationManager = new AnimationManager(baseFPS);
        }

        // METHODS of this class
        /// <summary>
        /// Logic used to draw a GameCharacter to the screen.
        /// </summary>
        /// <param name="sb">The Spritebatch from Game1.</param>
        public virtual void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            if (this.debugActive)
            {
                Debug_Lib.DebugLib.DrawRectOutline(sb,
                    new Rectangle((int)(bounds.X + cameraOffset.X), (int)(bounds.Y + cameraOffset.Y), bounds.Width, bounds.Height),
                    5, Color.White);
            }                
        }
        /// <summary>
        /// Logic and actions that GameCharacters will carry out during the Game Loop. 
        /// </summary>
        /// <param name="gt">Gametime from Game1.</param>
        public virtual void Update(GameTime gt)
        {
            this.previousPosition = this.position;
            this.animationManager.Update(gt);
            base.Update(gt);
        }
        /// <summary>
        /// The things to occur whenever a character interacts with a tile that cant be walked on
        /// </summary>
        /// <param name="map">a reference to the entire map</param>
        /// <param name="axis">the axis being checked. Can either be 'x' or 'y'</param>
        public void TileCollisionLogic(TileMap map, char axis)
        {
            for (int i = 0; i < map.LengthInTiles; i++)
            {
                for (int j = 0; j < map.WidthInTiles; j++)
                {
                    Tile tile = map[i, j];

                    if (this.bounds.Intersects(tile.WorldBounds) && !tile.IsWalkable)
                    {
                        if (axis == 'x')
                        {
                            this.position.X = previousPosition.X;
                        }
                        else
                        {
                            this.position.Y = previousPosition.Y;
                        }
                    }
                }
            }
        }
        /// <summary>
        /// A class to deduct hitpoints via damage done to a GameCharacter.
        /// </summary>
        /// <param name="damage">The amount of incoming damage.</param>
        public abstract void TakeDamage(float damage);
        /// <summary>
        /// Calculates the player's current rotation based on the mouse's position
        /// </summary>
        /// <returns>the angle (in radians) that the player is facing</returns>
        public abstract float GetRotation(Vector2 target);
    }
}
