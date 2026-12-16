using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.IO;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Threading;

namespace proj
{
    /// <summary>
    /// The home of what loads the game following file IO
    /// </summary>
    internal class MapLoader
    {
        // CONSTS, ENUMS, & EVENTS
        /// <summary>
        /// The directory that the levels are stored in
        /// </summary>
        const string LevelRootDirectory = "../../../levels/";

        /// <summary>
        /// The different kinds of objects in the game that can be spawned in via file IO
        /// </summary>
        public enum ObjectType
        {
            Player,
            Zombie,
            Horde,
            Rifle,
            Handgun,
            Shotgun,
            MedKit,
            Finish,
            None,
        }


        // METHODS
        /// <summary>
        /// Loads the level in its entirety, starting with the base level then the objects
        /// </summary>
        /// <param name="levelFilePath">the path to the tile map</param>
        /// <param name="levelObjectsPath">the path to the object map wrt the tile map</param>
        /// <param name="tileSize">the size of a tile</param>
        /// <param name="tileset">the tile set used for the level file path</param>
        /// <returns>the complete tilemap and global positions of each object that's
        /// ready to be instantiated/drawn</returns>
        public static Level LoadLevel(string levelFilePath, string levelObjectsPath, 
            int tileSize, Texture2D tileset, float scale)
        {
            Dictionary<string, TileDefinition> tileData = LoadTileKey(levelFilePath);
            Tile[,] loadedTiles = LoadTileMap(levelFilePath, tileSize, tileset,
                tileData);
            TileMap tileMap = new TileMap(loadedTiles, tileSize, tileset, scale);
            Dictionary<char, ObjectType> objectData = GetObjectData(levelObjectsPath);
            Dictionary<ObjectType, List<Vector2>> objectLocations = GetObjectLocations(levelObjectsPath,
                tileMap.LengthInTiles, tileMap.WidthInTiles, tileSize, scale, objectData);

            return new Level(tileMap, objectLocations);
        }

        /// <summary>
        /// Loads in the key of the tilemap that the programmer set--the first part to 
        /// loading the level
        /// </summary>
        /// <param name="path">the path to the level file's path</param>
        /// <returns>a dictionary containing the stringed key as its key
        /// and the definition of the tile (additional information on the tile)
        /// as the value</returns>
        private static Dictionary<string, TileDefinition> LoadTileKey(string path)
        {
            StreamReader sr = new StreamReader(LevelRootDirectory + path);
            string line;
            Dictionary<string, TileDefinition> fileData = new Dictionary<string, TileDefinition>();

            while ((line = sr.ReadLine()) != null)
            {
                line = line.Trim();

                // Is the line blankspace or a comment? If so, skip it!
                if (string.IsNullOrWhiteSpace(line) || line[0] == '#')
                {
                    continue;
                }

                /*
                 * Now, begin by getting the number of dashes. The number of dashes dictate the 
                 * whether the line is trying to give a fileKey KeyValuePair or it's potentially
                 * a syntax error on one programmer's fault.
                 */
                string[] potentialKey = line.Split('-');

                // We've found a key!
                if (potentialKey.Length == 4)
                {
                    /*
                     * Note that crashes are meant to happen if there are syntax errors, thus
                     * try-catch-finally isn't used at all here.
                     */
                    TileDefinition tileKey = new TileDefinition(
                        int.Parse(potentialKey[2]),
                        bool.Parse(potentialKey[3]));

                    fileData[potentialKey[0].Trim()] = tileKey;
                }
                // We ran out of keys :<
                else
                {
                    sr.Close();
                    break;
                }
            }

            return fileData;
        }

        /// <summary>
        /// Loads each tile given a dictionary of tile definitions
        /// </summary>
        /// <param name="path">the path to the level file's path</param>
        /// <param name="tileSize">the size of each tile</param>
        /// <param name="tileset">the tileset being used</param>
        /// <param name="tileKeys">a reference to each of the tile definitions</param>
        /// <returns>the loaded map</returns>
        private static Tile[,] LoadTileMap(string path, int tileSize, Texture2D tileset,
            Dictionary<string, TileDefinition> tileKeys)
        {
            StreamReader sr = new StreamReader(LevelRootDirectory + path);
            string line;
            List<Tile[]> rows = new List<Tile[]>();

            while ((line = sr.ReadLine()) != null)
            {
                /*
                 * The way to differentiate between a comment and a key is via 
                 * knowing the number of commas. Commas are prohibited in every form
                 * in keys, so as a result, that can be used to some sort of advantage
                 */
                string[] potentialRow = line.Split(',');

                // We know based on these conditions that it's not worth searching this line.
                if (string.IsNullOrWhiteSpace(line) || line[0] == '#' || potentialRow.Length == 1)
                {
                    continue;
                }

                /*
                 * Now that there's a confirmation that this potential row is, in fact, a row, we
                 * can begin storing it in a glorified jagged array.
                 */
                // Consider the number of elements in the row. Thats the array size
                int rowLength = potentialRow.Length;

                /*
                 * We still need a reference to the current row, so before adding it to the list,
                 * make an additional reference to it
                 */
                Tile[] currentRow = new Tile[rowLength];
                rows.Add(currentRow);

                // Go through the entire row, using the data found from the map to create new tiles
                for (int currentTileIndex = 0; currentTileIndex < potentialRow.Length; 
                    currentTileIndex++)
                {
                    string tileKey = potentialRow[currentTileIndex].Trim();
                    TileDefinition currentTileDef = tileKeys[tileKey];

                    currentRow[currentTileIndex] = new Tile(currentTileDef.IsWalkable, 
                        currentTileDef.MapIndex, tileSize, tileset);
                }
            }
            sr.Close();

            /*
             * Once the loop is done, it means we've (hopefully) made the full map.
             * We need to check whether the size is actually consistent across each row
             * THEN we can make it into a 2D array.
             */
            int baseTileCount = rows[0].Length;

            for (int row = 0; row < rows.Count; row++)
            {
                // So far so good; just need to get out of the loop.
                if (rows[row].Length == baseTileCount)
                {
                    continue;
                }
                else
                {
                    throw new Exception($"Row {row + 1} in the file {path} isn't matching " +
                        $"the base tile count of {baseTileCount}");
                }
            }

            /*
             * Once everything is checked, we can make it into a 2D array, using the number of 
             * arrays as the columns
             */
            Tile[,] newMap = new Tile[baseTileCount, rows.Count];

            for (int y = 0; y < rows.Count; y++)
            {
                for (int x = 0; x < baseTileCount; x++)
                {
                    newMap[x, y] = rows[y][x];
                }
            }

            return newMap;
        }
        
        /// <summary>
        /// Uses data from a path to get the key that the user/programmer set for
        /// objects on the map
        /// </summary>
        /// <param name="path">the location in the directory as to where the objects are</param>
        /// <returns>a complete key, featuring the characters and what the ObjectType
        /// would be for that key</returns>
        private static Dictionary<char, ObjectType>GetObjectData(string path)
        {
            StreamReader sr = new StreamReader(LevelRootDirectory + path);
            string line;
            Dictionary<char, ObjectType> objectData = 
                new Dictionary<char, ObjectType>();

            while ((line = sr.ReadLine()) != null)
            {
                line = line.Trim();

                // Is the line blankspace or a comment? If so, skip it!
                if (string.IsNullOrWhiteSpace(line) || line[0] == '#')
                {
                    continue;
                }

                /*
                 * Now, begin by getting the number of dashes. The number of dashes dictate the 
                 * whether the line is trying to give an objectData KeyValuePair or it's
                 * potentially a syntax error on one programmer's fault.
                 */
                string[] potentialKey = line.Split(':');

                // We've found a key!
                if (potentialKey.Length == 3)
                {
                    /*
                     * Note that crashes are meant to happen if there are syntax errors, thus
                     * try-catch-finally isn't used at all here.
                     */
                    char objectKey = char.Parse(potentialKey[2].Trim());

                    objectData[objectKey] = (ObjectType)Enum.Parse(
                        typeof(ObjectType), 
                        potentialKey[0]);
                }
                // We ran out of keys :<
                else
                {
                    sr.Close();
                    break;
                }
            }

            return objectData;
        }

        /// <summary>
        /// Gets the locations of each object wrt each tile's location
        /// </summary>
        /// <param name="path">the file path containing information on the objects</param>
        /// <param name="mapLength">the length of the map wrt tile count</param>
        /// <param name="mapWidth">the width of the map wrt tile count</param>
        /// <param name="tileSize">the base size of each tile</param>
        /// <param name="scale">the scale of the tiles</param>
        /// <returns>a dictionary containing the locations of each object that's featured in 
        /// the level</returns>
        private static Dictionary<ObjectType, List<Vector2>> GetObjectLocations(string path, int mapLength,
            int mapWidth, int tileSize, float scale, Dictionary<char, ObjectType> key)
        {
            StreamReader sr = new StreamReader(LevelRootDirectory + path);
            string line;
            Dictionary<ObjectType, List<Vector2>> positionsOfItems =
                new Dictionary<ObjectType, List<Vector2>>();
            int consideringRow = 0;
            float scaledTileSize = tileSize * scale;

            while ((line = sr.ReadLine()) != null)
            {
                line = line.Trim();

                /*
                 * To tell whether the row is apart of the key or the actual values we want,
                 * we can split for each instance of a comma, as they're not permitted in the
                 * keys.
                 */
                string[] row = line.Split(',');

                // We know based on these conditions that it's not worth searching this line.
                if (string.IsNullOrWhiteSpace(line) || line[0] == '#' || row.Length == 1)
                {
                    continue;
                }

                // Consider the number of elements in the row. That's the array size
                int rowLength = row.Length;

                // Ensure to check whether the x-dimension for the row matches that of the map.
                if (rowLength != mapLength)
                {
                    throw new Exception($"Row {consideringRow + 1} isn't matching the map's " +
                        $"tile length of {mapLength}");
                }

                /*
                 * Go through the entire row, using the data found from the map to create new
                 * ObjectTypes
                 */
                for (int currentTileIndex = 0; currentTileIndex < row.Length;
                    currentTileIndex++)
                {
                    /*
                     * Get a reference to the object first. Note that an error is meant to be 
                     * thrown, as try-catch-finally isn't meant to be used in this case.
                     */
                    char potentialObjectType = char.Parse(row[currentTileIndex].Trim());
                    ObjectType foundObject = key[potentialObjectType];

                    /*
                     * Get the position of where the item will sit. It should be at the center of 
                     * the tile.
                     */
                    Vector2 positionOfItem = new Vector2(
                        currentTileIndex * scaledTileSize + scaledTileSize / 2f,
                        consideringRow * scaledTileSize + scaledTileSize / 2f);

                    /*
                     * Ensure to instantiate the list if it doesn't exist first. Only afterward,
                     * add the position of the item
                     */
                    if (!positionsOfItems.ContainsKey(foundObject))
                    {
                        positionsOfItems[foundObject] = new List<Vector2>();
                    }

                    positionsOfItems[foundObject].Add(positionOfItem);
                }

                /*
                 * After each for-loop iteration, the current column increases, as it's now 
                 * considering the next row
                 */
                consideringRow++;
            }
            sr.Close();

            /*
             * Finally, before returning the position of items, ensure that it matches
             * the map's dimensions
             */
            if (consideringRow != mapWidth)
            {
                throw new Exception($"The current number of columns ({consideringRow}) in {path}" +
                    $"does not match the number of columns in the corresponding map, " +
                    $"which is {mapWidth}");
            }

            return positionsOfItems;
        }
    }
}
