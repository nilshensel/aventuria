using Aventuria.GameLevels;
namespace Aventuria
{
	internal class Level 
	{
		/// <summary>
		/// loads a level. non-persistent entities get destroyed before a level is loaded!
		/// </summary>
		/// <param name="level"></param>
		public static void Load(Level level) {
			Program.currentLevel.OnEnd();
			
			if(Program.entityList.Count > 0) {
				for(int i=Program.entityList.Count-1; i>=0; i--) {
					if(!Program.entityList[i].IsPersistent) Program.entityList[i].Destroy();
				}
			}

			Program.currentLevel = level;

			Program.currentLevel.OnStart();
        }

		/// <summary>
		/// the method that gets called for a single frame when this level is loaded
		/// </summary>
		public virtual void OnStart() {}

		/// <summary>
		/// the method that gets called for a single frame when this level is unloaded
		/// </summary>
		public virtual void OnEnd() {}

	}
}
