using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace proj
{
    /// <summary>
    /// A data structure to hold a a group of tiles
    /// </summary>
    internal class TileMap
    {
        // FIELDS
        private Tile[,] map;
        private int tileSize;
        private float scale;
        private Texture2D tileset;

        // PROPERTIES
        /// <summary>
        /// Returns the length of the TileMap tiles
        /// </summary>
        public int LengthInTiles
        {
            get
            {
                return this.map.GetLength(0);
            }
        }

        /// <summary>
        /// Returns the width of the TileMap in tiles
        /// </summary>
        public int WidthInTiles
        {
            get
            {
                return this.map.GetLength(1);
            }
        }

        /// <summary>
        /// Returns the length of the TileMap in pixels
        /// </summary>
        public int LengthInPixels
        {
            get
            {
                return (int)Math.Round(this.map.GetLength(0) * this.tileSize * this.scale);
            }
        }

        /// <summary>
        /// Returns the width of the TileMap in pixels
        /// </summary>
        public int WidthInPixels
        {
            get
            {
                return (int)Math.Round(this.map.GetLength(1) * this.tileSize * this.scale);
            }
        }

        /// <summary>
        /// An indexer that allows to get the tile in the TileMap
        /// </summary>
        /// <param name="x">the x-coordinate of the TileMap</param>
        /// <param name="y">the y-coordinate of the TileMap</param>
        /// <returns>the desired tile at (x,y)</returns>
        public Tile this[int x, int y]
        {
            get
            {
                return this.map[x, y];
            }
        }


        // CONSTRUCTOR
        public TileMap(Tile[,] map, int tileSize, Texture2D tileset, float scale)
        {
            this.map = map;
            this.tileSize = tileSize;
            this.tileset = tileset;
            this.scale = scale;
            SetTileWorldBounds();
        }


        // METHODS
        /// <summary>
        /// Sets the world bounds of every tile once they're within a TileMap.
        /// </summary>
        private void SetTileWorldBounds()
        {
            for(int i = 0; i < this.map.GetLength(0); i++)
            {
                for (int j = 0; j < this.map.GetLength(1); j++)
                {
                    this.map[i, j].SetWorldBounds(
                        i,
                        j,
                        this.tileSize,
                        this.scale);
                }
            }
        }

        /// <summary>
        /// Draws the tile onto the map
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object used in G1</param>
        public void Draw(SpriteBatch sb, Vector2 cameraOffset)
        {
            /*
             * The nested for-loop is in reverse due to how we need to iterate through each row,
             * not column
             */
            for (int y = 0; y < this.map.GetLength(1); y++)
            {
                for (int x = 0; x < this.map.GetLength(0); x++)
                {
                    Tile tile = this.map[x, y];

                    /*
                     * After the tile is found, its global position can be calculated by
                     * taking whatever tile it is in the 2D array and multiplying them by the tile
                     * size.
                     */
                    sb.Draw(
                        this.tileset,
                        new Vector2(
                            x * this.tileSize * this.scale + cameraOffset.X,
                            y * this.tileSize * this.scale + cameraOffset.Y),
                        tile.SourceRectangle,
                        Color.White,
                        0f,
                        Vector2.Zero,
                        this.scale,
                        SpriteEffects.None,
                        0f);
                }
            }
        }
    }
}
