using System.Numerics;
using Raylib_cs;

namespace Aventuria.Methods
{
	public static partial class Method
	{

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
