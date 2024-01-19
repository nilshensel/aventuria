using Aventuria.Engine.Methods;
using Aventuria.Engine.SaveSystem;
using Aventuria.Methods;
using Aventuria.TextureManagement;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class PauseButton : Entity
    {
        private int MarginLeft;
        private int MarginTop;

        private ManagedTexture button = TextureManager.LoadMTexture("button_pause", @"Objects\UI\button_pause.png");

        public PauseButton(int X, int Y)
        {
            MarginLeft = Defaults.WindowWidth - X - button.Width;
            MarginTop = Y;
            new UIButton('p', MarginLeft + button.Width - 20, MarginTop + button.Height - 8);
        }

        public override void OnGUI()
        {
            TextureManager.DrawMTexture(button, 0, MarginLeft, MarginTop);
        }

  //      public override void OnLogic()
  //      {
		//	if (Raylib.IsKeyDown(KeyboardKey.KEY_P))
		//	{
		//		EntitySpawner.player.Destroy();
		//		SaveLoadSystem.SaveFile(false);
		//		Level.Load(new PauseScreen());
		//	}
		//}

		public override void EndLogic() // todo
		{
			if (Raylib.IsKeyDown(KeyboardKey.KEY_P))
			{
				EntitySpawner.player.Destroy();
				SaveLoadSystem.SaveFile(false);
				Level.Load(new PauseScreen());
				DestroyKeys(); // deletes keys spawned by pausing game
			}

		}

		public void DestroyKeys()
		{
			List<Entity> keys = Entity.GetAll(typeof(Items.Key));
			foreach (Entity k in keys) 
			{
				k.Destroy();
			}
		}
        
	}
}
