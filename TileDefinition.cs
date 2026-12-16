using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace proj
{
    /// <summary>
    /// A fairly-malleable definition of a tile
    /// </summary>
    internal struct TileDefinition
    {
        // FIELDS
        private int mapIndex;
        private bool isWalkable;


        // PROPERTIES
        /// <summary>
        /// Returns the position on a a tileset that the tile would be if it were condensed into
        /// a 1D array
        /// </summary>
        public int MapIndex
        {
            get
            {
                return this.mapIndex;
            }
        }

        /// <summary>
        /// Returns whether this particular tile can be walked over by any GameCharacters
        /// </summary>
        public bool IsWalkable
        {
            get
            {
                return this.isWalkable;
            }
        }


        // CONSTRUCTOR
        /// <summary>
        /// Defines each aspect of what makes a TileDefinition... well, a defined
        /// Tile Definition
        /// </summary>
        /// <param name="mapIndex">the position on a a tileset that the tile would be if 
        /// it were condensed into</param>
        /// <param name="isWalkable">whether this particular tile can be walked over by any 
        /// GameCharacters</param>
        public TileDefinition(int mapIndex, bool isWalkable)
        {
            this.mapIndex = mapIndex;
            this.isWalkable = isWalkable;
        }
    }
}
