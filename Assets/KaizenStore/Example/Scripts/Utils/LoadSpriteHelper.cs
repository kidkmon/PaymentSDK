using UnityEngine;

namespace KaizenStore
{
    public class LoadSpriteHelper
    {
        public static Sprite Load(string imageName, string spriteName)
        {
            Sprite[] allSprites = Resources.LoadAll<Sprite>(imageName);

            foreach (var sprite in allSprites)
            {
                if (sprite.name == spriteName)
                {
                    return sprite;
                }
            }
            return null;
        }
    }
}
