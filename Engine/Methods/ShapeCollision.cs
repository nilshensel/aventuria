using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

using Raylib_cs;

namespace Aventuria.Methods
{
	/*
    public static partial class Collision {
		
		/// <summary>
		/// checks a rectangle for colliding entities
		/// </summary>
		/// <param name="center"></param>
		/// <param name="radius"></param>
		/// <param name="targetType"></param>
		/// <returns>returns the first entity found, or null if none was found</returns>
		public static Entity? CollisionRectangle(Rectangle rectangle, Type? targetType = null) {
			foreach(Entity e in Program.entityList) {
				if(!e.Hitbox.Enabled) continue;
				if(targetType != null && e.GetType() != targetType) continue;

				if(Raylib.CheckCollisionRecs(rectangle, e.Hitbox.Rect)) return e;
			}

			return null;
		}

		/// <summary>
		/// checks a rectangle for colliding entities
		/// </summary>
		/// <param name="center"></param>
		/// <param name="radius"></param>
		/// <param name="targetType"></param>
		/// <returns>a List of entities that were found</returns>
		public static List<Entity> CollisionRectangleList(Rectangle rectangle, Type? targetType = null) {
			List<Entity> returnList = new List<Entity>();

			foreach(Entity e in Program.entityList) {
				if(!e.Hitbox.Enabled) continue;
				if(targetType != null && e.GetType() != targetType) continue;

				if(Raylib.CheckCollisionRecs(rectangle, e.Hitbox.Rect)) returnList.Add(e);
			}

			return returnList;
		}
		

		/// <summary>
		/// checks a circle for colliding entities
		/// </summary>
		/// <param name="center"></param>
		/// <param name="radius"></param>
		/// <param name="targetType"></param>
		/// <returns>returns the first entity found, or null if none was found</returns>
		public static Entity? CollisionCircle(Vector2 center, float radius, Type? targetType = null) {
			foreach(Entity e in Program.entityList) {
				if(!e.Hitbox.Enabled) continue;
				if(targetType != null && e.GetType() != targetType) continue;

				if(Raylib.CheckCollisionCircleRec(center, radius, e.Hitbox.Rect)) return e;
			}

			return null;
		}

		/// <summary>
		/// checks a circle for colliding entities
		/// </summary>
		/// <param name="center"></param>
		/// <param name="radius"></param>
		/// <param name="targetType"></param>
		/// <returns>a List of entities that were found</returns>
		public static List<Entity> CollisionCircleList(Vector2 center, float radius, Type? targetType = null) {
			List<Entity> returnList = new List<Entity>();

			foreach(Entity e in Program.entityList) {
				if(!e.Hitbox.Enabled) continue;
				if(targetType != null && e.GetType() != targetType) continue;

				if(Raylib.CheckCollisionCircleRec(center, radius, e.Hitbox.Rect)) returnList.Add(e);
			}

			return returnList;
		}
    }
	*/
}
