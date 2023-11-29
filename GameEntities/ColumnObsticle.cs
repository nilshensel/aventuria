using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameEntities
{
    internal class ColumnObsticle : Entity 
    {
        private Tiles hole;
        private Entity holeObsticle { get; set; }
        private Vector2 origin;



        public ColumnObsticle(int X, int Y, int width = 16, int height = 30)
        {
            SetHitbox(width, height, true);
            this.X = X;
            this.Y = Y;
            hole = new Tiles(@"\Objects\column.png");
        }
        public override void OnDraw()
        {
            Rectangle destRec = new Rectangle(X, Y, hole.FrameWidth * 2, hole.FrameHeight * 2);
            Raylib.DrawTexturePro(hole.tile, hole.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

        }
        
    }
}
