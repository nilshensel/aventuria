using Aventuria.Engine.Helpers;
using Aventuria.Engine.Methods;
using Aventuria.Engine.SoundManagement;
using Aventuria.Items;
using Aventuria.TextureManagement;
using Raylib_cs;
using System.Numerics;

namespace Aventuria.GameLevels.Layout.Interface
{
    internal class Inventory : Entity
    {
        private int MarginTop;
        private int MarginLeft;
        private int Offset;
        private ManagedTexture tile = TextureManager.LoadMTexture("inventory_slot", @"Objects\UI\inventory_slot.png", new Vector2(0, 0), 2);
        private static Items.Items[] inventoryItem = new Items.Items[4];
        private static UIButton[] inventoryButton = new UIButton[3];
        private static bool[] buttonStatus = new bool[3];

        public Inventory(int marginright, int marginbottom, Items.Items initial)
        {
            MarginTop = Defaults.WindowHeight - (marginbottom + 16);
            MarginLeft = Defaults.WindowWidth - (marginright + tile.Width);
            Offset = tile.Width + 4;

            inventoryButton[0] = new UIButton('1', MarginLeft - (Offset * 2) + (tile.Width / 2) - 8, MarginTop, buttonStatus[0]);
            inventoryButton[1] = new UIButton('2', MarginLeft - Offset + (tile.Width / 2) - 8, MarginTop, buttonStatus[0]);
            inventoryButton[2] = new UIButton('3', MarginLeft + (tile.Width / 2) - 8, MarginTop, buttonStatus[0]);

            MarginTop -= (tile.Height - 8);

            if (initial != null)
            {
                addItem(initial);
                initial.Destroy();
            }
        }

        public override void OnGUI()
        {
            TextureManager.DrawMTexture(tile, 1, MarginLeft, MarginTop);
            TextureManager.DrawMTexture(tile, 1, MarginLeft - Offset, MarginTop);
            TextureManager.DrawMTexture(tile, 1, MarginLeft - Offset * 2, MarginTop);


            if (inventoryItem[0] != null)
            {
                TextureManager.DrawMTexture(tile, 1, MarginLeft - Offset * 3, MarginTop);
            }

            inventoryButton[0].Toggle(buttonStatus[0]);
            inventoryButton[1].Toggle(buttonStatus[1]);
            inventoryButton[2].Toggle(buttonStatus[2]);

            for (int i = 0; i < inventoryItem.Length; i++)
            {
                if (inventoryItem[i] != null && inventoryItem[i].texture != null)
                {
                    TextureManager.DrawMTexture(inventoryItem[i].Texture, 0, MarginLeft - Offset * (3 - i) + 4, MarginTop + 4);
                }
            }
        }

        public override void OnLogic()
        {
            if (Raylib.IsKeyDown(KeyboardKey.KEY_ONE))
            {
                useItem(1);
            }
            if (Raylib.IsKeyDown(KeyboardKey.KEY_TWO))
            {
                useItem(2);
            }
            if (Raylib.IsKeyDown(KeyboardKey.KEY_THREE))
            {
                useItem(3);
            }

            if (!EntitySpawner.player.hasKey)
            {
                inventoryItem[0] = null;
            }
        }

        public void addItem(Items.Items toAdd)
        {
            bool itemAdded = false;
            if (Helpers.IsType(ref toAdd, typeof(Key)))
            {
                inventoryItem[0] = toAdd;
                itemAdded = true;
            }
            else
            {
                for (int i = 1; i < inventoryItem.Length; i++)
                {
                    if (inventoryItem[i] == null && toAdd.texture != null)
                    {
                        inventoryItem[i] = toAdd;
                        itemAdded = true;

                        if (Helpers.IsType(ref toAdd, typeof(HealthPack)))
                        {
                            buttonStatus[i - 1] = true;
                        }

                        break;
                    }
                }
            }

            if (itemAdded)
            {
                if (!Helpers.IsType(ref toAdd, typeof(HealthPack)))
                {
                    toAdd.Effect();
                }
                toAdd.Destroy();
                SoundManager soundManager = new SoundManager("/Sounds/Item.wav");
                soundManager.PlaySound(0.1f);
            }
        }

        public void useItem(int slot)
        {
            if (inventoryItem[slot] != null && Helpers.IsType(ref inventoryItem[slot], typeof(HealthPack)))
            {
                buttonStatus[slot] = false;
                inventoryItem[slot].Effect();
                inventoryItem[slot] = null;
            }
        }

		public Items.Items[] GetItems()
		{
			return inventoryItem;
		}

		public void ClearInventory()
		{
			for (int i = 0; i < inventoryItem.Length; i++)
			{
				if (inventoryItem[i] != null)
				{
					inventoryItem[i].Destroy();
					inventoryItem[i] = null;
				}
			}
		}
	}
}
