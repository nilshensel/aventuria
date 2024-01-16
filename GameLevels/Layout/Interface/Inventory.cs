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
        private ManagedTexture tile = TextureManager.LoadMTexture("inventory_slot", @"Objects\UI\inventory_slot.png", new Vector2(0, 0), 1);
        private static Items.Items[] inventoryItem = new Items.Items[3];

        public Inventory(int marginright, int marginbottom, Items.Items initial)
        {
            MarginTop = Defaults.WindowHeight - (marginbottom + 16);
            MarginLeft = Defaults.WindowWidth - (marginright + tile.Width);
            Offset = tile.Width + 4;

            new UIButton('1', MarginLeft - (Offset * 2) + (tile.Width / 2) - 8, MarginTop);
            new UIButton('2', MarginLeft - Offset + (tile.Width / 2) - 8, MarginTop);
            new UIButton('3', MarginLeft + (tile.Width / 2) - 8, MarginTop);

            MarginTop -= (tile.Height - 8);

            if (initial != null)
            {
                addItem(initial);
                initial.Destroy();
            }
        }

        public override void OnGUI()
        {
            TextureManager.DrawMTexture(tile, 0, MarginLeft, MarginTop);
            TextureManager.DrawMTexture(tile, 0, MarginLeft - Offset, MarginTop);
            TextureManager.DrawMTexture(tile, 0, MarginLeft - Offset * 2, MarginTop);

            for (int i = 0; i < inventoryItem.Length; i++)
            {
                if (inventoryItem[i] != null && inventoryItem[i].texture != null)
                {
                    TextureManager.DrawMTexture(inventoryItem[i].Texture, 0, MarginLeft - Offset * (2 - i) + 4, MarginTop + 4);
                }
            }
        }

        public override void OnLogic()
        {
            if (Raylib.IsKeyDown(KeyboardKey.KEY_ONE))
            {
                useItem(0);
            }
            if (Raylib.IsKeyDown(KeyboardKey.KEY_TWO))
            {
                useItem(1);
            }
            if (Raylib.IsKeyDown(KeyboardKey.KEY_THREE))
            {
                useItem(2);
            }
        }

        public void addItem(Items.Items toAdd)
        {
            bool itemAdded = false;

            for (int i = 0; i < inventoryItem.Length; i++)
            {
                if (inventoryItem[i] == null && toAdd.texture != null)
                {
                    inventoryItem[i] = toAdd;
                    itemAdded = true;
                    break;
                }
            }

            if (!itemAdded)
            {
                toAdd.Effect();
            }
        }

        public void useItem(int slot)
        {
            if (inventoryItem[slot] != null)
            {
                inventoryItem[slot].Effect();
                inventoryItem[slot] = null;
            }
        }

        public void useKey()
        {
            for (int i = 0; i < inventoryItem.Length; i++)
            {
                if (inventoryItem[i] != null)
                {
                    if (inventoryItem[i].GetType() == typeof(Key))
                    {
                        useItem(i);
                        break;
                    }
                }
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
