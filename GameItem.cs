using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
namespace proj
{
    /// <summary>
    /// The different types of items
    /// </summary>
    public enum ItemType
    {
        Fist, 
        Handgun, 
        Rifle,
        Shotgun,
        MedKit,
        Finish
    }

    /// <summary>
    /// An item that exists in the game to be interacted with
    /// </summary>
    internal class GameItem : GameObject
    {
        // ENUMS, EVENTS, & CONSTS
        public event Action<GameItem> PickedUpItem;

        //Fields
        ItemType itemType;


        // Properties
        /// <summary>
        /// Returns the type of item the GameItem represents on the map
        /// </summary>
        public ItemType ItemType
        {
            get
            {
                return this.itemType;
            }
        }

        //Constructors
        /// <summary>
        /// A constructor for items instantiating them with their types.
        /// </summary>
        /// <param name="type">the type of item that's coming in</param>
        /// <param name="bounds">the hitbox of the item</param>
        /// <param name="sprite">the sprite of the item</param>
        /// <param name="debugActive">whether debug mode is on</param>
        public GameItem(ItemType type, Vector2 position, Rectangle bounds, Texture2D sprite, 
            bool debugActive) 
            : base(bounds, position, sprite, debugActive)
        {
            this.itemType = type;
            this.bounds.X = (int)Math.Round(this.position.X);
            this.bounds.Y = (int)Math.Round(this.position.Y);
        }


        /// <summary>
        /// Handles the collision of the items
        /// If medkit - Heals one of three hit points, Item is destroyed
        /// If a weapon - replaces the players weapon with this one.
        /// Possible implementation: Player "throws" their weapon back. 
        /// </summary>
        /// <param name="collidedObject"></param>
        public override void CollisionLogic(GameObject collidedObject)
        {
            if (bounds.Intersects(collidedObject.Bounds))
            {
                if (collidedObject is Player player)
                {
                    this.PickedUpItem.Invoke(this);
                }
            }
        }

        public void Update(GameTime gt, Vector2 cameraOffset)
        {
            bounds.X = (int)Math.Round(position.X - bounds.Width / 2f);
            bounds.Y = (int)Math.Round(position.Y - bounds.Height / 2f);
        }

        /// <summary>
        /// Sets the item of any GameItem to be that of a new ItemType/Texture
        /// </summary>
        /// <param name="newItemType">the ItemType this item will be switching to</param>
        /// <param name="newItemTexture">the new ItemType's texture that it'll be switching 
        /// to</param>
        public void SetNewItem(ItemType newItemType, Texture2D newItemTexture)
        {
            this.itemType = newItemType;
            this.sprite = newItemTexture;
        }

        public override void Draw(SpriteBatch _spriteBatch, Vector2 cameraOffset) {

            base.Draw(_spriteBatch, cameraOffset);

            if(itemType is ItemType.Finish)
            {
                _spriteBatch.Draw(
                    sprite,                                         // The texture to be drawn
                    new Rectangle(                                  // The rectangle of where the texture will be drawn at
                        (int)(position.X + cameraOffset.X),
                        (int)(position.Y + cameraOffset.Y - 0),
                        1000,
                        1000),
                    sprite.Bounds,                                  // The rectangle of where the texture will be drawn at wrt the sprite
                    Color.White,                                    // The color of the sprite (always white)
                    3.14f / 2f,                                     // The rotation of the sprite, in radians
                    new Vector2(                                    // The origin of where this rotation occurs (which should always be the center of bounds)
                        this.bounds.Width / 2,
                        this.bounds.Height / 2
                        ),
                    SpriteEffects.None,                             // Any active SpriteEffects (shouldn't ever be any)
                    0.0f                                            // Drawing layer
                );
            }
            else
            {
                _spriteBatch.Draw(
                    sprite,
                    new Rectangle(
                        (int)Math.Round(this.Position.X + cameraOffset.X),
                        (int)Math.Round(this.position.Y + cameraOffset.Y),
                        this.bounds.Width,
                        this.bounds.Height),
                    Color.White);
            }

            base.Draw(_spriteBatch, cameraOffset);
        }
    }
}
