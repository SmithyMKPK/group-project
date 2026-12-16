using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System;

namespace proj
{
    public enum GameState
    {
        StartMenu,
        Play,
        MenuSettings,
        Credits,
        GameOver,
        GameWin,
        None
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private GameState currentGameState;
        private GameState pendingGameState;

        // Player-intensive fields
        private Player player;
        private Texture2D bulletSprite;
        private Dictionary<string, Dictionary<string, Texture2D[]>> playerSprites;
        private Camera camera;

        // Sound
        private Song soundtrack1;
        private Song carStart;
        private Song ambiance;
        private Song shot;

        // Enemy-intensive fields
        private Dictionary<string, Texture2D[]> enemySprites;

        // Manager fields
        private ProjectileManager projectileManager;
        private ItemManager itemManager;

        //Asset Fields for Menu
        //field names start with "button" for easier searching
        private Texture2D menuBackground;
        private Texture2D buttonStart;
        private Texture2D buttonSettings;
        private Texture2D buttonCredit;
        private Texture2D uncheckedCheckbox;
        private Texture2D checkedCheckbox;
        private Texture2D buttonBack;
        private SpriteFont bigMenuText; // names will be changed given time to their actual fonts & sizes once we come up w/ them
        private SpriteFont smallMenuText;
        private SpriteFont bigDebugAndCreditsText;

        // Asset fields for items
        private Texture2D handgunSprite;
        private Texture2D rifleSprite;
        private Texture2D shotgunSprite;
        private Texture2D medKitSprite;
        private Texture2D finishSprite;

        // Asset fields for tilemaps
        private Texture2D lvl1Tileset;

        // Asset technical fields
        private Vector2 center;
        private List<UIElement> activeMenuElements;
        private TileMap loadedLevelTileMap;

        // Menu-necessary fields
        private MouseState currentMouseState;
        private MouseState previousMouseState;

        // Game-necessary fields
        bool isDebugOn;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            // Makes the window bigger and borderless

            #if DEBUG
                Window.IsBorderless = false;
            #else
                Window.IsBorderless = true;
            #endif
            this._graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            this._graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
            this._graphics.ApplyChanges();

            // Gets the center of the window based on the size of the player's display
            this.center = new Vector2(
                GraphicsDevice.Viewport.Width / 2f,
                GraphicsDevice.Viewport.Height / 2f);

            // Initializes the sprite references for the player and enemy
            this.playerSprites = new Dictionary<string, Dictionary<string, Texture2D[]>>();
            this.enemySprites = new Dictionary<string, Texture2D[]>();

            // Loads the content
            base.Initialize();

            // The state needs to be AFTER base.Initialize so all of the content can be loaded
            this.pendingGameState = GameState.StartMenu;
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            this.menuBackground = Content.Load<Texture2D>("menu_assets/MenuBackground");
            this.buttonStart = Content.Load<Texture2D>("menu_assets/START");
            this.buttonSettings = Content.Load<Texture2D>("menu_assets/SETTINGS");
            this.buttonCredit = Content.Load<Texture2D>("menu_assets/CREDITS");
            this.buttonBack = Content.Load<Texture2D>("menu_assets/BACK");
            this.uncheckedCheckbox = Content.Load<Texture2D>("menu_assets/unchecked_checkbox");
            this.checkedCheckbox = Content.Load<Texture2D>("menu_assets/checked_checkbox");
            this.smallMenuText = Content.Load<SpriteFont>("fonts/zombies_brainless_50");
            this.bigMenuText = Content.Load<SpriteFont>("fonts/zombies_brainless_150");
            this.bigDebugAndCreditsText = Content.Load<SpriteFont>("fonts/arial_50");
            this.lvl1Tileset = Content.Load<Texture2D>("tilesets/neighborhood_tileset");


            // Loading sounds
            soundtrack1 = Content.Load<Song>("audio/soundtrack_01");
            ambiance = Content.Load<Song>("audio/ambiance");
            carStart = Content.Load<Song>("audio/carstart");
            shot = Content.Load<Song>("shot");

            // Lowered the volume b/c at its loudest it kind of hurts the ears.
            MediaPlayer.Volume = 0.2f;
            MediaPlayer.Play(soundtrack1);

            // TODO: use this.Content to load your game content here
            // First, load each of the player's frames wrt each gun
            Texture2D[] gun1PlayerIdleFrames = LoadAnimation("player_sprites/gun_1/idle",
                "survivor-idle_handgun");
            Texture2D[] gun1PlayerMoveFrames = LoadAnimation("player_sprites/gun_1/move",
                "survivor-move_handgun");
            Texture2D[] gun1PlayerShootFrames = LoadAnimation("player_sprites/gun_1/shoot",
                "survivor-shoot_handgun");

            Texture2D[] gun2PlayerIdleFrames = LoadAnimation("player_sprites/gun_2/idle",
                "survivor-idle_shotgun");
            Texture2D[] gun2PlayerMoveFrames = LoadAnimation("player_sprites/gun_2/move",
                "survivor-move_shotgun");
            Texture2D[] gun2PlayerShootFrames = LoadAnimation("player_sprites/gun_2/shoot",
                "survivor-shoot_shotgun");

            Texture2D[] gun3PlayerIdleFrames = LoadAnimation("player_sprites/gun_3/idle",
                "survivor-idle_rifle");
            Texture2D[] gun3PlayerMoveFrames = LoadAnimation("player_sprites/gun_3/move",
                "survivor-move_rifle");
            Texture2D[] gun3PlayerShootFrames = LoadAnimation("player_sprites/gun_3/shoot",
                "survivor-shoot_rifle");

            // Transform these variables into respective dictionaries for the Player class
            Dictionary<string, Texture2D[]> playerMoveFrames = new Dictionary<string, Texture2D[]>
            {
                {"handgun", gun1PlayerMoveFrames},
                {"shotgun", gun2PlayerMoveFrames},
                {"rifle", gun3PlayerMoveFrames}
            };

            Dictionary<string, Texture2D[]> playerIdleFrames = new Dictionary<string, Texture2D[]>
            {
                {"handgun", gun1PlayerIdleFrames},
                {"shotgun", gun2PlayerIdleFrames},
                {"rifle", gun3PlayerIdleFrames}
            };

            Dictionary<string, Texture2D[]> playerShootFrames = new Dictionary<string, Texture2D[]>
            {
                {"handgun", gun1PlayerShootFrames},
                {"shotgun", gun2PlayerShootFrames},
                {"rifle", gun3PlayerShootFrames}
            };

            // Next, load each of the enemy's specific frames
            Texture2D[] enemyAttackFrames = LoadAnimation("enemy_sprites/attack",
                "skeleton-attack");
            Texture2D[] enemyMoveFrames = LoadAnimation("enemy_sprites/move",
                "skeleton-move");
            Texture2D[] enemyIdleFrames = LoadAnimation("enemy_sprites/idle",
                "skeleton-idle");

            /*
             * After the frames are loaded, we can add them to their respective fields for when 
             * they're actually needed
             */
            this.playerSprites["move"] = playerMoveFrames;
            this.playerSprites["idle"] = playerIdleFrames;
            this.playerSprites["shoot"] = playerShootFrames;
            this.enemySprites["attack"] = enemyAttackFrames;
            this.enemySprites["move"] = enemyMoveFrames;
            this.enemySprites["idle"] = enemyIdleFrames;

            // Finally, load and upload any necessary misc sprites that're still needed
            this.bulletSprite = Content.Load<Texture2D>("bullet");
            this.rifleSprite = Content.Load<Texture2D>("item_sprites/Rifle_Icon");
            this.handgunSprite = Content.Load<Texture2D>("item_sprites/Handgun_Icon");
            this.medKitSprite = Content.Load<Texture2D>("item_sprites/MedKit_Icon");
            this.shotgunSprite = Content.Load<Texture2D>("item_sprites/Shotgun_Icon");
            finishSprite = Content.Load<Texture2D>("item_sprites/car");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            /* 
             * First, the pending game state needs to be checked to ensure that any timing
             * issues are accounted for before it can happen
             */
            if (pendingGameState != GameState.None)
            {
                ChangeState(this.pendingGameState);
                this.pendingGameState = GameState.None;
            }

            switch (this.currentGameState)
            {
                case GameState.StartMenu:
                case GameState.GameOver:
                case GameState.MenuSettings:
                case GameState.Credits:
                case GameState.GameWin:
                    this.previousMouseState = currentMouseState;
                    this.currentMouseState = Mouse.GetState();
                    
                    foreach (UIElement uiElement in this.activeMenuElements)
                    {
                        /*
                         * Consider any buttons that might need to be updated if they're 
                         * embedded in a container
                         */
                        if (uiElement is BoxContainer boxContainer)
                        {
                            UIElement[] boxChildren = boxContainer.Children;

                            foreach (UIElement boxChild in boxChildren)
                            {
                                if (boxChild is Button button)
                                {
                                    button.CheckIfPressed(currentMouseState,
                                        previousMouseState);
                                }
                            }
                        }
                    }
                    break;
                case GameState.Play:
                    // Updating for projectiles
                    this.projectileManager.Update(gameTime);


                    // Updating for characters
                    Vector2 cameraOffset = this.center - camera.Postiion;
                    CharacterManager.Instance.Update(gameTime, cameraOffset);
                    // Updating for items
                    this.itemManager.Update(gameTime, cameraOffset);

                    // Updating the camera's position
                    this.camera.FollowTarget(this.player,
                        new Vector2(
                            this.GraphicsDevice.Viewport.Width,
                            this.GraphicsDevice.Viewport.Height),
                        new Vector2(
                            this.loadedLevelTileMap.LengthInPixels,
                            this.loadedLevelTileMap.WidthInPixels));

                    // Changing to GameOver
                    if(player.HitPoints <= 0)
                    {
                        ChangeState(GameState.GameOver);
                    }
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Gray);

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            // TODO: Add your drawing code here
            //GameState Draw Switch
            switch (currentGameState)
            {
                case GameState.StartMenu:
                case GameState.MenuSettings:
                case GameState.Credits:
                case GameState.GameOver:
                case GameState.GameWin:
                    DrawBackground();
                    foreach (UIElement uiElement in this.activeMenuElements)
                    {
                        uiElement.Draw(this._spriteBatch);
                    }
                    break;
                case GameState.Play:
                    Vector2 cameraOffset = this.center - camera.Postiion;

                    this.loadedLevelTileMap.Draw(this._spriteBatch, cameraOffset);
                    //Drawing player health
                    _spriteBatch.DrawString(smallMenuText,
                        $"HEALTH: {player.HitPoints}/5",
                        new Vector2(20, 20),
                        Color.White);

                    // Drawing for Characters
                    CharacterManager.Instance.Draw(_spriteBatch, cameraOffset);

                    // Drawing for Projectiles
                    this.projectileManager.Draw(this._spriteBatch, cameraOffset);

                    // Drawing for items
                    this.itemManager.Draw(this._spriteBatch, cameraOffset);

                    break;
            }


            this._spriteBatch.End();

            base.Draw(gameTime);
        }

        /// <summary>
        /// Helper to assist in loading animation
        /// </summary>
        /// <param name="folder">the path to the folder that contains each frame 
        /// (must be .png)</param>
        /// <param name="prefix">the assigned prefix that each frame must follow to work</param>
        /// <returns>the loaded Texture2D's based on a given folder's files.</returns>
        private Texture2D[] LoadAnimation(string folder, string prefix)
        {
            // First gather the number of frames that are in the file
            int frameCount = Directory.GetFiles($"Content/{folder}/", "*.xnb").Length;
            Texture2D[] frames = new Texture2D[frameCount];

            /*
             * NOTE: This method assumes that each sprite is named correctly and accounts for 
             * every frame. If it doesn't exist, an error will be thrown.
             */
            for (int i = 0; i < frameCount; i++)
            {
                frames[i] = Content.Load<Texture2D>($"{folder}/{prefix}_{i}");
            }

            return frames;
        }

        /// <summary>
        /// Sets the debug status to represent that of when the program is in debug mode
        /// </summary>
        private void AlterDebugStatus()
        {
            foreach (UIElement uiElement in this.activeMenuElements)
            {
                uiElement.DebugActive = this.isDebugOn;
            }
        }

        #region GameState Stuffs
        /// <summary>
        /// Draws out the background to be the size of the entire screen
        /// </summary>
        private void DrawBackground()
        {
            this._spriteBatch.Draw(this.menuBackground,
                this.GraphicsDevice.Viewport.Bounds,
                Color.White);
        }

        /// <summary>
        /// Allows specific logic to be done whenever a state is exited.
        /// Not all states need to have these kinds of properties, but it's useful and
        /// beneficial to still have this.
        /// </summary>
        private void ExitState()
        {
            switch (this.currentGameState)
            {
                // Most of the menu states can follow the same set of logic.
                case GameState.StartMenu:
                case GameState.GameOver:
                case GameState.MenuSettings:
                case GameState.Credits:
                    if (this.activeMenuElements != null)
                        this.activeMenuElements.Clear();
                    break;
                // References to each of the current managers should be nullified
                case GameState.Play:
                    this.projectileManager = null;
                    this.itemManager = null;
                    this.activeMenuElements.Clear();
                    CharacterManager.Instance.ClearReferences();
                    break;
            }
        }

        /// <summary>
        /// Allows specific logic to be done whenever a state is entered.
        /// Not all states need to have these kinds of properties, but it's useful and
        /// beneficial to still have this.
        /// <remarks>This typically involves specific UI nodes that need to be 
        /// added/considered</remarks>
        /// </summary>
        private void EnterState()
        {
            switch (this.currentGameState)
            {
                case GameState.StartMenu:
                    /*
                     * Creates each button that the menu needs to have.
                     * NOTE: If you guys don't like where things are positioned or how things 
                     * currently are, it's the reason why I left them as variables. Do what y'all
                     * want w/ em ^-^
                     * 
                     * ADDITIONAL NOTE: Due to the behaviors of Containers, the positions of the 
                     * buttons no longer matter and the width/height of the containers also don't
                     * matter, as they'll all be calculated on their own.
                     */
                    Button startButton = new Button(
                        new Rectangle(
                            0,
                            0, 
                            this.buttonStart.Width,
                            this.buttonStart.Height),
                        this.buttonStart);
                    Button creditsButton = new Button(
                        new Rectangle(
                            0,
                            0,
                            this.buttonCredit.Width,
                            this.buttonCredit.Height),
                        this.buttonCredit);
                    Button settingsButton = new Button(
                        new Rectangle(
                            0,
                            0,
                            this.buttonSettings.Width,
                            this.buttonSettings.Height),
                        this.buttonSettings);
                    Label introLabel = new Label(
                        "The Last Minute",
                        this.bigMenuText);
                    Label instructionsLabel = new Label(
                        "Point to aim\n" +
                        "MB1 to shoot\n" +
                        "WASD to move\n" +
                        "Make it to your car",
                        this.smallMenuText);

                    startButton.Pressed += OnStartButtonPressed;
                    creditsButton.Pressed += OnCreditsButtonPressed;
                    settingsButton.Pressed += OnSettingsButtonPressed;

                    HBoxContainer menuButtonContainer = new HBoxContainer(
                        new Rectangle(
                            (int)this.center.X - 600,
                            (int)this.center.Y,
                            0,
                            0),
                        40,
                        new List<UIElement> { creditsButton, startButton, settingsButton }
                        );

                    VBoxContainer menuLabelContainer = new VBoxContainer(
                        new Rectangle(
                            (int)this.center.X - 850,
                            100,
                            0,
                            0),
                        10,
                        new List<UIElement> { introLabel, instructionsLabel }
                        );

                    this.activeMenuElements = new List<UIElement>
                    {
                        menuButtonContainer,
                        menuLabelContainer
                    };
                    break;
                case GameState.Play:
                    // First, get the raw level
                    Level currentLevel = MapLoader.LoadLevel("level_1_map.txt",
                        "level_1_objects.txt",
                        32,
                        this.lvl1Tileset, 5.5f);

                    // Set the tile map to the necessary reference based on the selected level
                    this.loadedLevelTileMap = currentLevel.TileMap;

                    /*
                     * We have the player's initial position, meaning that we can now load it
                     * with its correct positions in mind
                     */
                    this.player = new Player(
                        new Rectangle(0, 0, 170, 170),
                        currentLevel.ObjectLocations[MapLoader.ObjectType.Player][0],
                        null,
                        this.isDebugOn,
                        5,
                        this.playerSprites["move"],
                        this.playerSprites["idle"],
                        this.playerSprites["shoot"]);

                    // Now, we must set the managers up.
                    CharacterManager.Instance.StorePlayer(player);
                    CharacterManager.Instance.StoreCurrentMap(this.loadedLevelTileMap);
                    List<IShootable> shootables = CharacterManager.Instance.LoadEnemies(
                        currentLevel.ObjectLocations, this.enemySprites, this.isDebugOn);

                    /*
                     * Now that we have a reference to each of the shootables and the enemies are loaded, 
                     * the projectileManager can be used.
                     */
                    this.projectileManager = new ProjectileManager(this.player, this.bulletSprite, 
                        shootables);

                    this.itemManager = new ItemManager(this.rifleSprite, this.shotgunSprite, 
                        this.medKitSprite, finishSprite, this.handgunSprite, 
                        currentLevel.ObjectLocations, this.isDebugOn);

                    //Next and finally, we can begin subscribing events to one another
                    // Subscribes the CharacterManager's EnemyHit method to the ProjectileManager's event.
                    projectileManager.EnemyHit += CharacterManager.Instance.EnemyHit;

                    // Subscribes the ProjectileManager's event to remove dead enemies from its list when they die.
                    CharacterManager.Instance.JustDied += projectileManager.RemoveShootable;

                    /*
                     * Subscribes the ItemManager's event to switch the scene to GameWin when the
                     * player wins
                     */
                    this.itemManager.PlayerWon += OnPlayerWin;

                    // Finally, make the camera 
                    this.camera = new Camera(this.player.Position);
                    break;
                case GameState.Credits:
                    Button backCreditsButton = new Button(
                        new Rectangle(
                            0,
                            0,
                            this.buttonStart.Width,
                            this.buttonStart.Height),
                        this.buttonBack);

                    Label bigCreditsLabel = new Label(
                        "CREDITS",
                        this.bigMenuText);
                    Label nameOfCredits = new Label(
                        "The Last Minute\n" +
                        "Paarth Pugalia, Kai Reed, Avery Schrader, Adon Smith Griffin\n\n" +
                        "ASSETS",
                        this.smallMenuText);
                    Label assetsCreditSection = new Label(
                        "itch.io, opengameart.org", this.bigDebugAndCreditsText);
                    Label nameOfSpecialThanks = new Label(
                        "SPECIAL THANKS", this.smallMenuText);
                    Label specialThanksNames = new Label(
                        "\"FAVG\"\n" +
                        "\"TGaMS\"", bigDebugAndCreditsText);

                    VBoxContainer creditsContainer = new VBoxContainer(
                        new Rectangle(
                            (int)this.center.X - 2500,
                            (int)this.center.Y - 700,
                            0,
                            0),
                        100,
                        new List<UIElement> { bigCreditsLabel, nameOfCredits, assetsCreditSection, 
                            nameOfSpecialThanks, specialThanksNames, backCreditsButton}
                        );

                    this.activeMenuElements = new List<UIElement>
                    {
                        creditsContainer,
                        backCreditsButton
                    };

                    backCreditsButton.Pressed += OnBackButtonPressed;

                    break;

                case GameState.GameOver:
                    Label bigGameOverLabel = new Label(
                        "game over", this.bigMenuText);
                    Label gameOverDescription = new Label(
                        "you failed to get to your car and got mauled", this.smallMenuText);
                    Button backGameOverButton = new Button(
                        new Rectangle(
                            0,
                            0,
                            this.buttonStart.Width,
                            this.buttonStart.Height),
                        this.buttonBack);

                    VBoxContainer goContainer = new VBoxContainer(
                        new Rectangle(
                            (int)this.center.X - 1250,
                            (int)this.center.Y - 300,
                            0,
                            0),
                        50,
                        new List<UIElement>
                        {
                            bigGameOverLabel, gameOverDescription, backGameOverButton
                        });
                    this.activeMenuElements = new List<UIElement>
                    {
                        goContainer
                    };

                    backGameOverButton.Pressed += OnBackButtonPressed;
                    break;
                case GameState.MenuSettings:
                    /*
                     * The two UI elements in the menu would be the the checkbox and the back
                     * button to return back to the main menu
                     */
                    Checkbox debugModeCheckbox = new Checkbox(
                        new Rectangle(
                            0,
                            0, 
                            this.uncheckedCheckbox.Width,
                            this.uncheckedCheckbox.Height),
                        this.isDebugOn,
                        this.checkedCheckbox,
                        this.uncheckedCheckbox);
                    Button backSettingsButton = new Button(
                        new Rectangle(
                            0,
                            0,
                            this.buttonStart.Width,
                            this.buttonStart.Height),
                        this.buttonBack);

                    Label bigSettingsLabel = new Label(
                        "SETTINGS",
                        this.bigMenuText);
                    Label checkboxSubtextLabel = new Label(
                        "Enable for info on the player enemy + " +
                        "hitboxes of each game object.",
                        this.smallMenuText);

                    VBoxContainer mainVBoxContainer = new VBoxContainer(
                        new Rectangle(
                            (int)this.center.X - 1650,
                            (int)this.center.Y - 375,
                            0,
                            0),
                        50,
                        new List<UIElement>
                        { bigSettingsLabel, debugModeCheckbox,
                        checkboxSubtextLabel, backSettingsButton }
                        );

                    this.activeMenuElements = new List<UIElement>
                    {
                        mainVBoxContainer
                    };

                    debugModeCheckbox.Toggled += OnDebugButtonToggled;
                    backSettingsButton.Pressed += OnBackButtonPressed;
                    
                    break;
                case GameState.GameWin:
                    Label bigGameWinLabel = new Label(
                        "game won", this.bigMenuText);
                    Label gameWinDescription = new Label(
                        "you successfully got to your car and live to see another day!",
                        this.smallMenuText);
                    Button backGameWinButton = new Button(
                        new Rectangle(
                            0,
                            0,
                            this.buttonStart.Width,
                            this.buttonStart.Height),
                        this.buttonBack);

                    VBoxContainer gwContainer = new VBoxContainer(
                        new Rectangle(
                            (int)this.center.X - 1500,
                            (int)this.center.Y - 300,
                            0,
                            0),
                        50,
                        new List<UIElement>
                        {
                            bigGameWinLabel, gameWinDescription, backGameWinButton
                        });
                    this.activeMenuElements = new List<UIElement>
                    {
                        gwContainer
                    };

                    backGameWinButton.Pressed += OnBackButtonPressed;
                    break;
            }

            /*
             * Universally, the nodes that were just created, no matter what, have to have its 
             * debug status considered
             */
            AlterDebugStatus();
        }

        /// <summary>
        /// Centralizes the process of changing a state entirely
        /// </summary>
        /// <param name="toWhat">the state to be changed into</param>
        private void ChangeState(GameState toWhat)
        {
            ExitState();
            this.currentGameState = toWhat;
            EnterState();
        }

        /// <summary>
        /// The logic needed for when the start button is pressed
        /// </summary>
        private void OnStartButtonPressed()
        {
            this.pendingGameState = GameState.Play;
        }
        
        /// <summary>
        /// The logic needed for when the settings button is pressed
        /// </summary>
        private void OnSettingsButtonPressed()
        {
            this.pendingGameState = GameState.MenuSettings;
        }

        /// <summary>
        /// The logic needed for when the credits button is pressed
        /// </summary>
        private void OnCreditsButtonPressed()
        {
            this.pendingGameState = GameState.Credits;
        }

        /// <summary>
        /// The logic needed for when the debug checkbox/button is pressed
        /// </summary>
        private void OnDebugButtonToggled(bool isToggledOn)
        {
            this.isDebugOn = isToggledOn;
            AlterDebugStatus();
        }

        /// <summary>
        /// The logic needed for when any of the back buttons (from the menu) are pressed
        /// </summary>
        private void OnBackButtonPressed()
        {
            this.pendingGameState = GameState.StartMenu;
        }

        /// <summary>
        /// The logic needed for whenever the player wins
        /// </summary>
        private void OnPlayerWin()
        {
            this.pendingGameState = GameState.GameWin;
        }
        #endregion
    }
}
