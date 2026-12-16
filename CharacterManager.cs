using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using proj;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static proj.MapLoader;

namespace proj
{
    internal sealed class CharacterManager
    {
        // FIELDS of this class
        private static CharacterManager instance;
        private Player player;
        private List<Enemy> enemies;
        private TileMap currentMap;

        // Events
        public event Action<IShootable> JustDied;

        // PROPERTIES of this class
        /// <summary>
        /// The instance of the character manager.
        /// </summary>
        public static CharacterManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new CharacterManager();
                }
                return instance;
            }
        }
        public Player Player
        {
            get { return player; }
        }

        // CTORS of this class
        /// <summary>
        /// Creation of the empty character manager.
        /// </summary>
        private CharacterManager()
        {
            enemies = null;
            player = null;
        }

        // METHODS of this class
        /// <summary>
        /// Update for the CharacterManager, handling collision logic.
        /// </summary>
        /// <param name="gt"></param>
        public void Update(GameTime gt, Vector2 cameraOffset)
        {
            // Updates the player
            this.player.Update(gt, cameraOffset, this.currentMap);

            // Checking enemy-to-player collision
            if (enemies != null && player != null)
            {
                for (int i = 0; i < enemies.Count; i++)
                {
                    Enemy currentEnemy = enemies[i];
                    currentEnemy.Update(gt);

                    /*
                     * Due to how the AnimationManager is updated in the base update (or in this
                     * case, the Zombie's Update method), we need to check for whether the
                     * attack animation needs to be ceased
                     */
                    if (currentEnemy.IsAttacking &&
                        currentEnemy.AnimationManager.IsAnimationFinished)
                    {
                        currentEnemy.IsAttacking = false;

                        currentEnemy.State = Enemy.ZombieState.Chasing;
                    }

                    // When an enemy hits the player
                    if (player.Bounds.Intersects(currentEnemy.Bounds) &&
                        currentEnemy.State == Enemy.ZombieState.Chasing)
                    {
                        currentEnemy.State = Enemy.ZombieState.Attacking;
                        currentEnemy.IsAttacking = true;
                        currentEnemy.SetAnimation();
                        player.TakeDamage(1);
                    }

                    // When an enemy detects the player
                    if (currentEnemy.DetectionRange.IntersectsWith(player.Bounds) &&
                        currentEnemy.State != Enemy.ZombieState.Attacking)
                        currentEnemy.State = Enemy.ZombieState.Chasing;

                    // We want enemies to move towards the player when they detect them.
                    if (currentEnemy.State == Enemy.ZombieState.Chasing)
                    {
                        // Create a new vector for the enemies to follow
                        Vector2 direction = player.Position - currentEnemy.Position;

                        // This code will only run if the vector is not zero
                        if (direction != Vector2.Zero)
                        {
                            direction.Normalize();
                        }

                        // Get the center of the player 
                        Vector2 playerCenter = new Vector2(
                            player.Bounds.X + player.Bounds.Width / 2f,
                            player.Bounds.Y + player.Bounds.Height / 2f);
                        // Change the enemy's rotation to be towards the player
                        currentEnemy.Rotation = currentEnemy.GetRotation(playerCenter);

                        // Finally, add the new direction to the enemy's position, causing it to move
                        Vector2 movement = direction * 100 * (float)gt.ElapsedGameTime.TotalSeconds;
                        Vector2 currentEnemyPosition = currentEnemy.Position;
                        Rectangle currentEnemyBounds = currentEnemy.Bounds;

                        currentEnemyPosition.X += movement.X;
                        currentEnemyPosition.X = MathHelper.Clamp(currentEnemyPosition.X, 0,
                            currentMap.LengthInPixels - currentEnemyBounds.Width / 2f);
                        currentEnemyBounds.X = (int)Math.Round(currentEnemyPosition.X -
                            currentEnemyBounds.Width / 2f);
                        currentEnemy.Position = currentEnemyPosition;
                        currentEnemy.Bounds = currentEnemyBounds;
                        currentEnemy.TileCollisionLogic(currentMap, 'x');

                        currentEnemyPosition = currentEnemy.Position;
                        currentEnemyBounds = currentEnemy.Bounds;

                        currentEnemyPosition.Y += movement.Y;
                        currentEnemyPosition.Y = MathHelper.Clamp(currentEnemyPosition.Y, 0,
                            currentMap.WidthInPixels - currentEnemyBounds.Height / 2f);
                        currentEnemyBounds.Y = (int)Math.Round(currentEnemyPosition.Y -
                            currentEnemyBounds.Height / 2f);
                        currentEnemy.Position = currentEnemyPosition;
                        currentEnemy.Bounds = currentEnemyBounds;
                        currentEnemy.TileCollisionLogic(currentMap, 'y');
                    }
                }
            }
        }
        /// <summary>
        /// Draws each character to the game
        /// </summary>
        /// <param name="sb">a reference to G1's SpriteBatch</param>
        public void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                enemies[i].Draw(sb, cameraOffset);
            }
            this.player.Draw(sb, cameraOffset);
        }
        /// <summary>
        /// Uploads the player to the manager's reference variable.
        /// </summary>
        /// <param name="player">The player.</param>
        public void StorePlayer(Player player)
        {
            if (this.player == null)
                this.player = player;
        }
        /// <summary>
        /// Uploads the map to the manager's reference variable
        /// </summary>
        /// <param name="tileMap">the tilemap.</param>
        public void StoreCurrentMap(TileMap tileMap)
        {
            this.currentMap = tileMap;
        }
        /// <summary>
        /// A method that acts on an enemy being hit.
        /// </summary>
        /// <param name="projectile">The projectile that hit the enemy.</param>
        /// <param name="target">The enemy hit.</param>
        public void EnemyHit(Projectile projectile, Enemy target)
        {
            if (target.HitPoints - projectile.Damage <= 0)
            {
                JustDied.Invoke(target);
                enemies.Remove(target);
            }
            target.OnHit(projectile);
        }
        
        /// <summary>
        /// Removes the references to the Player and enemies once the game concludes
        /// </summary>
        public void ClearReferences()
        {
            this.enemies.Clear();
            this.player = null;
        }

        /// <summary>
        /// Creates enemies based on their locations found from reading the level files
        /// </summary>
        /// <param name="objectLocations">a reference to each of the locations of all GameObjects
        /// </param>
        /// <param name="enemySprites">a reference to the sprites that each enemy uses for animation
        /// </param>
        /// <returns>a reference to each enemy in the form of IShootables for the next step
        /// of the level building process</returns>
        public List<IShootable> LoadEnemies(Dictionary<ObjectType, List<Vector2>> objectLocations,
            Dictionary<string, Texture2D[]> enemySprites, bool debugActive)
        {
            // Regardless of the level, all of them must have at least one enemy
            if (!objectLocations.ContainsKey(ObjectType.Zombie) && 
                !objectLocations.ContainsKey(ObjectType.Horde))
            {
                throw new Exception("All levels must contain at least one enemy");
            }

            /*
             * Once we know that there are references to enemies in the dictionary,
             * we can instantiate the reference to the Enemy list and the shootables
             * list
             */
            this.enemies = new List<Enemy>();
            List<IShootable> loadedShootables = new List<IShootable>();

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
                     * At this point, we know that there are three possible opportunities:
                     *      the current kvp's key is a horde, meaning we need to spawn in three
                     *      zombies
                     *      the current kvp's key is a zombie, meaning we need to spawn in one
                     *      zombie
                     *      the current kvp's key isn't a horde or zombie, meaning we need to
                     *      go to the next iteration
                     */
                    if (key == ObjectType.Zombie)
                    {
                        this.enemies.Add(
                            new Enemy(
                                new Rectangle(0, 0, 170, 170),
                                currentValue,
                                new Circle(
                                    (int)currentValue.X,
                                    (int)currentValue.Y,
                                    500),
                                null,
                                enemySprites["attack"],
                                enemySprites["move"],
                                enemySprites["idle"],
                                debugActive,
                                3));
                    }
                    else if (key == ObjectType.Horde)
                    {
                        /*
                         * To ensure the three zombies aren't just squished in each other, we
                         * can separate their Y-coordinate by a slight bit to give em just enough
                         * space.
                         */
                        for (int i = 1; i <= 3; i++)
                        {
                            this.enemies.Add(
                                new Enemy(
                                    new Rectangle(0, 0, 170, 170),
                                    new Vector2(
                                        currentValue.X + i,
                                        currentValue.Y * i),
                                    new Circle(
                                        (int)currentValue.X,
                                        (int)currentValue.Y * i * 20,
                                        500),
                                    null,
                                    enemySprites["attack"],
                                    enemySprites["move"],
                                    enemySprites["idle"],
                                    debugActive,
                                    3));
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
            }

            /*
             * The last thing to do is take the enemies that now exist in the list and explicitly
             * cast them into IShootables
             */
            foreach (Enemy enemy in this.enemies)
            {
                loadedShootables.Add((IShootable)enemy);
            }

            return loadedShootables;
        }
    }
}