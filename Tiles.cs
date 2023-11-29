using Raylib_cs;
using System;
using System.Numerics;

namespace Aventuria
{
    public class Tiles
    {
        public Texture2D tile;

        protected string path;
        public Rectangle SourceRectangle { get; private set; }
        public Rectangle DestinationRectangle { get; private set; }
        public Vector2 Origin { get; private set; }
        public int FrameHeight { get; private set; }
        public int FrameWidth { get; private set; }

        public Tiles(string path)
        {
            string aventuriaDirectory = Directory.GetCurrentDirectory(); //looking for individuall directory
            int levelsToGoUp = 3; // Define how many levels to go up

            for (int i = 0; i < levelsToGoUp; i++) // has to back down the paths
            {
                aventuriaDirectory = Directory.GetParent(aventuriaDirectory).FullName;
            }

            this.path = path;
            this.tile = Raylib.LoadTexture(aventuriaDirectory + path);

            InitializeRectangles(); // Call a method to initialize rectangles
        }

        // Method to initialize rectangles
        private void InitializeRectangles()
        {
            FrameWidth = tile.Width;
            FrameHeight = tile.Height;

            // Assign values to properties
            SourceRectangle = new Rectangle(0.0f, 0.0f, (float)FrameWidth, (float)FrameHeight);
            Origin = new Vector2(FrameWidth / 2, FrameHeight / 2);
        }
    }
}