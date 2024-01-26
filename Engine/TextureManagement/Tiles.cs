using Raylib_cs;
using System;
using System.Numerics;

namespace Aventuria
{
    public class Tiles
    {
        public Texture2D tile;
        public Rectangle SourceRectangle { get; private set; }
        public Vector2 Origin { get; private set; }
        public Tiles(string path)
        {
            string aventuriaDirectory = Directory.GetCurrentDirectory(); //looking for individuall directory
            int levelsToGoUp = 3; 
            for (int i = 0; i < levelsToGoUp; i++) // has to back down the paths
            {
                aventuriaDirectory = Directory.GetParent(aventuriaDirectory).FullName;
            }
            this.tile = Raylib.LoadTexture(aventuriaDirectory + path);
            InitializeRectangles(); 
        }
        private void InitializeRectangles()
        {
            // helps placing tiles later
            SourceRectangle = new Rectangle(0.0f, 0.0f, (float)tile.Width, (float)tile.Height);
            Origin = new Vector2(tile.Width / 2, tile.Height / 2);
        }
    }
}