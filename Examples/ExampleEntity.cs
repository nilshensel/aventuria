using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Raylib_cs;
using Aventuria.Methods;

namespace Aventuria.Examples
{
	internal class ExampleEntity : Entity {
		
		private int timeAlive = 0;	//you can add variables however you want

		public ExampleEntity() {	//you can't override a parent's variables in a child class directly, but you can set them in the child's constructor
			this.Speed = 1;
			this.Direction = -69;
			this.Friction = 0.01;	
		}

		public override void OnLogic()	{
			timeAlive++;

			Console.WriteLine(Speed);
		}
		public override void OnDraw() {
			Raylib.DrawRectangle((int)X, (int)Y, 32, 32, Color.LIGHTGRAY);
			Raylib.DrawText($"this entity has been alive for {timeAlive} game loops!", (int)X + 38, (int)Y, 20, Color.GRAY);
		}
	}
}
