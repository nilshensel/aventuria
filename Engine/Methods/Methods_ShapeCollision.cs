//using System.Drawing;
using System.Numerics;
using Raylib_cs;

namespace Aventuria.Methods
{
	public static partial class Method
	{

		#region lines

		/// <summary>
		/// checks if line is colliding with any entity of a given type
		/// </summary>
		/// <param name="lineStart"></param>
		/// <param name="lineEnd"></param>
		/// <param name="collisionPoint"></param>
		/// <param name="entityType"></param>
		/// <returns> Entity </returns>
		public static Entity? EntityCollisionLine(Vector2 lineStart, Vector2 lineEnd, out Vector2 collisionPoint, Type? entityType = null) {
			List<Entity> copyList = FindAllEntitiesOfType(entityType);
			copyList.RemoveAll(entity => !entity.Hitbox.Enabled);

			collisionPoint = new Vector2();

			Entity e;
			for(int i=0; i<copyList.Count; i++) {
				//get entity
				e = copyList[i];

				//get all sides of entity hitbox
				Vector2[,] linePairs = new Vector2[,] {
					{ new Vector2(e.Hitbox.Left, e.Hitbox.Top), new Vector2(e.Hitbox.Left, e.Hitbox.Bottom)},	//left
					{ new Vector2(e.Hitbox.Left, e.Hitbox.Top), new Vector2(e.Hitbox.Right, e.Hitbox.Top)},		//top
					{ new Vector2(e.Hitbox.Right, e.Hitbox.Top), new Vector2(e.Hitbox.Right, e.Hitbox.Bottom)},	//right
					{ new Vector2(e.Hitbox.Left, e.Hitbox.Bottom), new Vector2(e.Hitbox.Right, e.Hitbox.Bottom)},	//bottom
				};

				//check each side and if there's a collision return entity
				for(int j=0; j<4; j++) {
					if((bool)Raylib.CheckCollisionLines(lineStart, lineEnd, linePairs[j, 0], linePairs[j, 1], ref collisionPoint)) {
						return e;
					}
				}
			}

			return null;
		}
		public static Entity? EntityCollisionLine(Vector2 lineStart, Vector2 lineEnd, Type? entityType = null) {
			return EntityCollisionLine(lineStart, lineEnd, out _, entityType);
		}

		#endregion

		#region rectangles

		/// <summary>
		/// checks if a rectangle collides with a specific entity
		/// </summary>
		/// <param name="rectangle"></param>
		/// <param name="entity"></param>
		/// <returns> bool </returns>
		public static bool CollisionRectangle(Rectangle rectangle, Entity entity) {
			if(!entity.Hitbox.Enabled) return false;
			return Raylib.CheckCollisionRecs(rectangle, entity.Hitbox.Rect);
		}

		/// <summary>
		/// checks if a rectangle collides with any entity of a given type
		/// </summary>
		/// <param name="rectangle"></param>
		/// <param name="entityType"></param>
		/// <returns> the first entity found or null </returns>
		public static Entity? CollisionRectangle(Rectangle rectangle, Type entityType) {
			return Program.entityList.Find(
				entity
				=> entity.Hitbox.Enabled 
				&& entityType == null || (entity.GetType() == entityType || entity.GetType().IsSubclassOf(entityType))
				&& Raylib.CheckCollisionRecs(rectangle, entity.Hitbox.Rect)
			);
		}
		
		/// <summary>
		/// checks if a rectangle collides with any entities of a given type
		/// </summary>
		/// <param name="rectangle"></param>
		/// <param name="entityType"></param>
		/// <returns> a list of all entities found </returns>
		public static List<Entity> CollisionRectangleList(Rectangle rectangle, Type entityType) {
			List<Entity> result = new List<Entity>(
				Program.entityList.Where(
					entity
					=> entity.Hitbox.Enabled 
					&& entityType == null || (entity.GetType() == entityType || entity.GetType().IsSubclassOf(entityType))
					&& Raylib.CheckCollisionRecs(rectangle, entity.Hitbox.Rect))
			);

			return result;
		}

		#endregion


		#region circles
			
		/// <summary>
		/// checks if a circle collides with a specific entity
		/// </summary>
		/// <param name="rectangle"></param>
		/// <param name="entity"></param>
		/// <returns> bool </returns>
		public static bool CollisionCircle(Vector2 center, float radius, Entity entity) {
			if(!entity.Hitbox.Enabled) return false;
			return Raylib.CheckCollisionCircleRec(center, radius, entity.Hitbox.Rect);
		}

		/// <summary>
		/// checks if a circle collides with any entity of a given type
		/// </summary>
		/// <param name="rectangle"></param>
		/// <param name="entityType"></param>
		/// <returns> the first entity found or null </returns>
		public static Entity? CollisionCircle(Vector2 center, float radius, Type entityType) {
			return Program.entityList.Find(
				entity
				=> entity.Hitbox.Enabled 
				&& entityType == null || (entity.GetType() == entityType || entity.GetType().IsSubclassOf(entityType))
				&& Raylib.CheckCollisionCircleRec(center, radius, entity.Hitbox.Rect)
			);
		}
		
		/// <summary>
		/// checks if a circle collides with any entities of a given type
		/// </summary>
		/// <param name="rectangle"></param>
		/// <param name="entityType"></param>
		/// <returns> a list of all entities found </returns>
		public static List<Entity> CollisionCircleList(Vector2 center, float radius, Type entityType) {
			List<Entity> result = new List<Entity>(
				Program.entityList.Where(
					entity
					=> entity.Hitbox.Enabled 
					&& entityType == null || (entity.GetType() == entityType || entity.GetType().IsSubclassOf(entityType))
					&& Raylib.CheckCollisionCircleRec(center, radius, entity.Hitbox.Rect)
				)
			);

			return result;
		}
			
		#endregion
	}
}
