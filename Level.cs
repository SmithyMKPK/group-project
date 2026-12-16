using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;
using static proj.MapLoader;

namespace proj
{
    /// <summary>
    /// A fairly-malleable representation of what makes up a loaded level
    /// </summary>
    internal struct Level
    {
        // FIELDS
        private TileMap tileMap;
        private Dictionary<ObjectType, List<Vector2>> objectLocations;


        // PROPERTIES
        /// <summary>
        /// Returns the reference of a level's tilemap
        /// </summary>
        public TileMap TileMap
        {
            get
            {
                return this.tileMap;
            }
        }

        /// <summary>
        /// Returns the reference to a level's object locations wrt the tilemap
        /// </summary>
        public Dictionary<ObjectType, List<Vector2>> ObjectLocations
        {
            get
            {
                return this.objectLocations;
            }
        }


        // CONSTRUCTOR
        /// <summary>
        /// Organizes everything into a the struct that's needed for the level to be made
        /// </summary>
        /// <param name="tileMap">a reference to the complete tilemap</param>
        /// <param name="objectLocations">a reference to the complete list of
        /// object locations</param>
        public Level(TileMap tileMap, Dictionary<ObjectType, List<Vector2>> objectLocations)
        {
            this.tileMap = tileMap;
            this.objectLocations = objectLocations;
        }
    }
}
