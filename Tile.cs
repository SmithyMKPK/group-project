using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace proj
{
    /// <summary>
    /// A single tile, given a tileset
    /// </summary>
    internal class Tile
    {
        // FIELDS
        private bool isWalkable;
        private int tileIndex;
        private Texture2D tileset;
        private Rectangle sourceRectangle;
        private Rectangle worldBounds;


        // PROPERTIES
        /// <summary>
        /// Returns whether any GameObject can walk on top of the tile
        /// </summary>
        public bool IsWalkable
        {
            get
            {
                return this.isWalkable;
            }
        }

        /// <summary>
        /// Returns the bounds of the tile's rectangle with respec to the world
        /// </summary>
        public Rectangle WorldBounds
        {
            get
            {
                return this.worldBounds;
            }
        }

        /// <summary>
        /// Returns the rectangle that represents where the tile will be with respect to the 
        /// </summary>
        public Rectangle SourceRectangle
        {
            get
            {
                return this.sourceRectangle;
            }
        }


        // CONSTRUCTOR
        /// <summary>
        /// Defines the properties of the tile depending on what exactly it is
        /// </summary>
        /// <param name="isWalkable">whether any GameObject can move on top of the 
        /// tile's location</param>
        /// <param name="tileIndex">the location of the tile, if the tile set were to be converted
        /// into a 1D array</param>
        public Tile(bool isWalkable, int tileIndex, int tileSize, Texture2D tileset)
        {
            this.isWalkable = isWalkable;
            this.tileIndex = tileIndex;
            this.tileset = tileset;
            this.sourceRectangle = GetSourceRectangle(tileSize);
        }

        // METHODS
        /// <summary>
        /// Calculates the source rectangle with respect to the provided tileset
        /// </summary>
        /// <param name="tileSize">assuming the tile is a perfect square, the edge length of
        /// the tile</param>
        /// <returns>a rectangle of where the given tile is, with respect to the tileset</returns>
        private Rectangle GetSourceRectangle(int tileSize)
        {
            /*
             * To get the correct x/y coords given a tileset, the number of tiles per row needs
             * to be calculated
             */
            int tilesPerRow = this.tileset.Width / tileSize;

            // The x/y-position gets the exact column of the top-left corner
            int rectX = (this.tileIndex % tilesPerRow) * tileSize;
            int rectY = (this.tileIndex / tilesPerRow) * tileSize;

            return new Rectangle(rectX, rectY, tileSize, tileSize);
        }

        public void SetWorldBounds(int xInWorldMap, int yInWorldMap, int tileSize, float scale)
        {
            int scaledSize = (int)(tileSize * scale);

            this.worldBounds = new Rectangle(
                xInWorldMap * scaledSize,
                yInWorldMap * scaledSize,
                scaledSize,
                scaledSize);
        }
    }
}
