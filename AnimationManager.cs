using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;

namespace proj
{
    /// <summary>
    /// Manages the LOGIC behind animation
    /// 
    /// <remark>NOTE: Although an individual class is responsible with having its own 
    /// implementation of drawing animation (should probably have made that an interface), 
    /// they can all have their own animation manager.</remark>
    /// </summary>
    internal class AnimationManager
    {
        // FIELDS
        private Texture2D[] currentSprites;
        private int currentFrame;
        private double fps;
        private double secondsPerFrame;
        private double timeCounter;
        private bool isAnimationFinished;
        private bool isAnimationLooping;


        // PROPERTIES
        /// <summary>
        /// Returns the frame that's currently being played
        /// </summary>
        public Texture2D CurrentFrame
        {
            get
            {
                return currentSprites[currentFrame];
            }
        }

        /// <summary>
        /// Returns the number of frames a particular animation set has 
        /// <remarks>NOTE: This is under the assumption that there isn't a sprite sheet for 
        /// the player. Rather, it assumes there are separate images.</remarks>
        /// </summary>
        public int FrameCount
        {
            get
            {
                /* 
                 * Considers a warning message for instances where the frame count is suspiciously
                 * low.
                 */
                if (currentSprites.Length == 0)
                {
                    Debug.WriteLine("WARNING: There might not be any sprites to compute. " +
                        "You might wanna look at that.");
                }

                return currentSprites.Length;
            }
        }

        /// <summary>
        /// Returns whether the animation is finished or not
        /// </summary>
        public bool IsAnimationFinished
        {
            get
            {
                return this.isAnimationFinished;
            }
        }


        // CONSTRUCTOR
        /// <summary>
        /// Accounts for the FPS, or the frames that will occur each second 
        /// 
        /// <remarks>FPS cannot be changed upon instantiation</remarks>
        /// </summary>
        /// <param name="fps">defaulted to 10, but can be freely changed depending on 
        /// the speed of an object and what it specifically does</param>
        public AnimationManager(double fps = 10.0)
        {
            this.fps = fps;
            secondsPerFrame = 1.0 / fps;
            currentFrame = 0;
            timeCounter = 0.0;
        }


        // METHODS
        /// <summary>
        /// Grants a new sprite set to the current sprites being considered  while also resetting
        /// the other necessary counters
        /// </summary>
        /// <param name="sprites">a reference to the sprites to be used</param>
        public void SetAnimation(Texture2D[] sprites, bool isLooping = true)
        {
            currentSprites = sprites;
            currentFrame = 0;
            timeCounter = 0;
            this.isAnimationLooping = isLooping;
            this.isAnimationFinished = false;
        }

        /// <summary>
        /// Updates the animation based on time.
        /// </summary>
        /// <param name="gt">Info about time from MonoGame</param>
        public void Update(GameTime gt)
        {
            // First, ensure that, if the animation is finished, not to do anything
            if (this.isAnimationFinished)
            {
                return;
            }

            // ElapsedGameTime is the duration of the last GAME frame
            timeCounter += gt.ElapsedGameTime.TotalSeconds;

            // Has enough time passed to flip to the next frame?
            if (timeCounter >= secondsPerFrame)
            {
                // Change which frame is active, ensuring the frame is reset back to the first 
                currentFrame++;
                if (currentFrame >= FrameCount)
                {
                    if (this.isAnimationLooping)
                    {
                        this.currentFrame = 0;
                    }
                    else
                    {
                        this.currentFrame = FrameCount - 1;
                        this.isAnimationFinished = true;
                    }
                }

                // Reset the time counter, keeping remaining elapsed time
                timeCounter -= secondsPerFrame;
            }
        }
    }
}
