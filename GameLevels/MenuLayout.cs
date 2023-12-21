using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Aventuria.GameLevels
{
    public class MenuLayout : Entity
    {
        public Vector2 origin;
        List<Tiles> hoveredButtons;
        List<Tiles> buttons;
        List<Rectangle> destRecs;
        int hoveredButtonIndex;
        Tiles Frame;

        public MenuLayout()
        {
            View.SetTargetPosition(View.WindowWidth / 2, View.WindowHeight / 2, true); // Setting coordinate system to the top-left
            buttons = new List<Tiles>();
            hoveredButtons = new List<Tiles>();
            destRecs = new List<Rectangle>();

            CreateButton(@"\Objects\Start", 10, 50);
            CreateButton(@"\Objects\Laden", 10, 0);
            CreateButton(@"\Objects\Exit", 10, -50);
            Frame = new Tiles(@"\Objects\Frame_Menu.png");
        }

        public override void BeginDraw()
        {
            Rectangle destRec = new Rectangle(Defaults.WindowWidth / 10, Defaults.WindowHeight / 10 - 20 , Frame.FrameWidth * 10, Frame.FrameHeight * 10);

            Raylib.DrawTexturePro(Frame.tile, Frame.SourceRectangle, destRec, origin, 0.0f, Color.WHITE);

            for (int i = 0; i < destRecs.Count; i++)
            {
                if (i == hoveredButtonIndex)
                {
                    Raylib.DrawTexturePro(hoveredButtons[i].tile, buttons[i].SourceRectangle, destRecs[i], origin, 0.0f, Color.WHITE);
                }
                else
                {
                    Raylib.DrawTexturePro(buttons[i].tile, buttons[i].SourceRectangle, destRecs[i], origin, 0.0f, Color.WHITE);
                }
            }
        }

        public override void OnLogic()
        {
            // Check for mouse hover over buttons
            hoveredButtonIndex = -1;

            for (int i = 0; i < destRecs.Count; i++)
            {
                if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), destRecs[i]))
                {
                    hoveredButtonIndex = i; // Set the index of the hovered button
                    break; // Exit loop if a button is hovered
                }
            }
            if (Raylib.IsMouseButtonPressed(MouseButton.MOUSE_LEFT_BUTTON))
            {
                for (int i = 0; i < destRecs.Count; i++)
                {
                    if (Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), destRecs[i]))
                    {
                        HandleButtonClick(i);
                    }
                }
            }
        }

        public void CreateButton(string imagePath, float x, float y)
        {
            //Creation of button and their hoveredVersion
            Tiles button = new Tiles(imagePath + ".png");
            buttons.Add(button);

            Tiles hoveredButton = new Tiles(imagePath + "_h.png");
            hoveredButtons.Add(hoveredButton);

            Rectangle destRec = new Rectangle(Defaults.WindowWidth / 2 - button.FrameWidth / 2 - x, Defaults.WindowHeight / 2 - button.FrameHeight / 2 - y, button.FrameWidth, button.FrameHeight);
            destRecs.Add(destRec);
        }
        public void HandleButtonClick(int buttonIndex)
        {
            // Perform specific action based on the clicked button
            switch (buttonIndex)
            {
                case 0:
                    Level.Load(new Level1());
                    break;
                case 1:
                    break;
                case 2:
                    Raylib.CloseWindow();
                    break;
                default:
                    break;
            }
        }
    }
}