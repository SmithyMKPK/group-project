using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace proj
{
    /// <summary>
    /// Elements that can display text
    /// </summary>
    internal class Label : UIElement
    {
        // FIELDS
        private string text;
        private SpriteFont font;
        private Vector2 textSize;


        // PROPERTIES
        /// <summary>
        /// Returns/sets the value of the text shown on the label
        /// </summary>
        public string Text
        {
            get
            {
                return this.text;
            }
            set
            {
                this.text = value;
                SetTextSize();
            }
        }

        /// <summary>
        /// Sets the font to a particular value
        /// </summary>
        public SpriteFont Font
        {
            set
            {
                this.font = value;
            }
        }


        // CONSTRUCTOR
        /// <summary>
        /// Considers everything needed to create a label
        /// </summary>
        /// <param name="bounds">the rectangle that encompasses the label</param>
        /// <param name="text">the text that's on the label</param>
        /// <param name="font">the font the label is in</param>
        public Label(string text, SpriteFont font, Rectangle bounds = new Rectangle()) 
            : base(bounds)
        {
            this.text = text;
            this.font = font;
            SetTextSize();
        }


        // METHODS
        /// <summary>
        /// Sets the text size, or the horizontal and vertical boundaries that make up the 
        /// label
        /// </summary>
        public void SetTextSize()
        {
            this.textSize = this.font.MeasureString(text);
            this.bounds = new Rectangle(
                this.bounds.X,
                this.bounds.Y,
                (int)this.textSize.X,
                (int)this.textSize.Y);
        }

        /// <summary>
        /// Draws the label
        /// </summary>
        /// <param name="sb">a reference to the SpriteBatch object used in G1</param>
        public override void Draw(SpriteBatch sb)
        {
            base.Draw(sb);

            sb.DrawString(
                this.font,
                this.text,
                new Vector2(
                    this.bounds.X,
                    this.bounds.Y),
                Color.White);
        }
    }
}
