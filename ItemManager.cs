using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using static proj.MapLoader;

namespace proj
{
    /// <summary>
    /// Manages the items that are actively in a level
    /// </summary>
    internal class ItemManager
    {
        // CONSTS, EVENTS, AND ENUMS
        /// <summary>
        /// Invoked when the player wins the game.
        /// </summary>
        public event Action PlayerWon;


        // FIELDS
        private List<GameItem> activeItems;
        private Texture2D handgunSprite;
        private Texture2D rifleSprite;
        private Texture2D shotgunSprite;
        private Texture2D medKitSprite;
        private Texture2D finishSprite;


        // CONSTRUCTOR
        /// <summary>
        /// Accounts for each basic part of the manager to be built
        /// </summary>
        /// <param name="rifleSprite">a reference to the rifle's sprite</param>
        /// <param name="shotgunSprite">a reference to the shotgun's sprite</param>
        /// <param name="medKitSprite">a reference to the medkit's sprite</param>
        /// <param name="finishSprite">a reference to the finish mark's sprite</param>
        /// <param name="handgunSprite">a reference to the handgun's sprite</param>
        /// <param name="objectLocations">a reference to the location of each GameItem to be added
        /// </param>
        /// <param name="debugActive">whether debug mode is on or not</param>
        public ItemManager(Texture2D rifleSprite, Texture2D shotgunSprite, Texture2D medKitSprite, 
            Texture2D finishSprite, Texture2D handgunSprite, 
            Dictionary<ObjectType, List<Vector2>> objectLocations, bool debugActive)
        {
            this.handgunSprite = handgunSprite;
            this.rifleSprite = rifleSprite;
            this.shotgunSprite = shotgunSprite;
            this.medKitSprite = medKitSprite;
            this.finishSprite = finishSprite;
            this.activeItems = LoadItems(objectLocations, debugActive);
        }


        // METHODS
        /// <summary>
        /// Loads the items based on what was found in the respective file.io level
        /// </summary>
        /// <param name="objectLocations">a reference to the locations of each type of item</param>
        /// <returns></returns>
        private List<GameItem> LoadItems(Dictionary<ObjectType, List<Vector2>> objectLocations,
            bool debugActive)
        {
            List<GameItem> activeItems = new List<GameItem>();

            /*
             * The first thing to consider is whether there are any any items at all.
             * Items aren't required on a level (other than an end)
             */
            if (!objectLocations.ContainsKey(ObjectType.Finish))
            {
                throw new Exception("No finish/victory point found! All levels must " +
                    "have an ending!");
            }

            /*
             * If the program has made it here, then it means that there are some items to 
             * be considered. We need to find them and place them in the correct positions.
             */
            // The first thing to do here is iterate through the dictionary
            foreach (KeyValuePair<ObjectType, List<Vector2>> kvp in objectLocations)
            {
                /*
                 * These need to be separate references for the sake of not having
                 * to repeat the same reference over and over again
                 */
                ObjectType key = kvp.Key;
                List<Vector2> values = kvp.Value;

                /*
                 * Considering the formatting of objectLocations, we must go through each of the
                 * elements that are inside the list to ensure every enemy is created
                 */
                foreach (Vector2 currentValue in values)
                {
                    /*
                     * At this point, we know that there are two possible opportunities:
                     *      the current kvp's key is an item, meaning we need to spawn in the item
                     *      the current kvp's key is a zombie/horde, meaning we should skip to
                     *      the next iteration
                     */
                    switch (key)
                    {
                        case ObjectType.Rifle:
                            activeItems.Add(
                                new GameItem(
                                    ItemType.Rifle,
                                    currentValue,
                                    this.rifleSprite.Bounds,
                                    this.rifleSprite,
                                    debugActive));
                            break;
                        case ObjectType.Handgun:
                            activeItems.Add(
                                new GameItem(
                                    ItemType.Handgun,
                                    currentValue,
                                    this.handgunSprite.Bounds,
                                    this.handgunSprite,
                                    debugActive));
                            break;
                        case ObjectType.Shotgun:
                            activeItems.Add(
                                new GameItem(
                                    ItemType.Shotgun,
                                    currentValue,
                                    this.shotgunSprite.Bounds,
                                    this.shotgunSprite,
                                    debugActive));
                            break;
                        case ObjectType.MedKit:
                            activeItems.Add(
                                new GameItem(
                                    ItemType.MedKit,
                                    currentValue,
                                    this.medKitSprite.Bounds,
                                    this.medKitSprite,
                                    debugActive));
                            break;
                        case ObjectType.Finish:
                            activeItems.Add(
                                new GameItem(
                                    ItemType.Finish,
                                    currentValue,
                                    new Rectangle(finishSprite.Bounds.X, finishSprite.Bounds.Y,
                                    finishSprite.Bounds.Width, finishSprite.Bounds.Height),
                                    this.finishSprite,
                                    debugActive));
                            break;
                        default:
                            continue;
                    }
                }
            }

            /*
             * Before returning the items, subscribes their event to the necessary 
             * methods
             */
            foreach (GameItem gi in activeItems)
            {
                gi.PickedUpItem += OnItemCollision;
            }

            return activeItems;
        }

        /// <summary>
        /// Updates each item that's actively in the game
        /// </summary>
        /// <param name="gt">a reference to the GameTime object used in Game1</param>
        public void Update(GameTime gt, Vector2 cameraOffset)
        {
            for (int i = this.activeItems.Count - 1; i >= 0; i--)
            {
                this.activeItems[i].CollisionLogic(CharacterManager.Instance.Player);

                if (activeItems[i].ItemType is ItemType.Finish)
                {
                    activeItems[i].Update(gt, cameraOffset);
                }
            }
        }

        /// <summary>
        /// Draws each item that's actively in the game
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object used in G1</param>
        /// <param name="cameraOffset">how far the item should be based on the camera's position
        /// </param>
        public void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            for (int i = this.activeItems.Count - 1; i >= 0; i--)
            {
                this.activeItems[i].Draw(
                    sb,
                    cameraOffset);
            }
        }

        /// <summary>
        /// The actions meant to happen whenever the player collides with an item
        /// </summary>
        /// <param name="gi">the GameItem in question</param>
        private void OnItemCollision(GameItem gi)
        {
            Player player = CharacterManager.Instance.Player;

            /*
             * Because not all items can be picked up (rather, some can be just "used", we can
             * determine that through a switch statement
             */
            switch (gi.ItemType)
            {
                /*
                 * Each gun has the same property of getting picked up, thus we can use
                 * that feature alone to set the same logic to all of them.
                 */
                case ItemType.Handgun:
                case ItemType.Rifle:
                case ItemType.Shotgun:
                    /*
                     * The first thing to check is whether the player isn't on pickup cooldown.
                     * If they are, then the player's just gonna have to wait
                     */
                    if (!player.CanPickUp())
                    {
                        break;
                    }

                    /*
                     * If the player is off of cooldown, that means we just need to swap the
                     * ItemTypes and the asset representing that item
                     */
                    ItemType itemStorage = player.PlayerItem;
                    player.PlayerItem = gi.ItemType;
                    Texture2D correspondingTypeTexture = GetGunTexture(itemStorage);
                    gi.SetNewItem(itemStorage, GetGunTexture(itemStorage));
                    break;
                /*
                 * Other items, such as the MedKit, can only be used once, so it needs to be 
                 * promptly removed after usage
                 */
                case ItemType.MedKit:
                    player.TakeDamage(-1);

                    // The index needs to be found so that specific instance can be removed
                    int giIndex = this.activeItems.IndexOf(gi);
                    this.activeItems.RemoveAt(giIndex);
                    break;
                /*
                 * Finally, for when the player finishes the game, we need to shout it out so the 
                 * rest of the program can hear of the Player's victory
                 */
                case ItemType.Finish:
                    this.PlayerWon.Invoke();
                    break;
            }
        }

        /// <summary>
        /// Gets the corresponding gun texture depending on the ItemType the player had
        /// </summary>
        /// <param name="itemType">the ItemType the player had</param>
        /// <returns>the correct sprite that matches the given ItemType</returns>
        private Texture2D GetGunTexture(ItemType itemType)
        {
            switch (itemType)
            {
                case ItemType.Handgun:
                    return this.handgunSprite;
                case ItemType.Shotgun:
                    return this.shotgunSprite;
                case ItemType.Rifle:
                    return this.rifleSprite;
                default:
                    return null;
            }
        }
    }
}
