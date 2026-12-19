using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace ChuzzleClone.GameScripts;

public static class BallTextures
{
    /// <summary>Loads every ball sheet and reads its pixels once, before any explosion needs them.</summary>
    public static (BallColor Color, Texture2D Texture)[] Load(ContentManager content)
    {
        (BallColor Color, Texture2D Texture)[] textures =
        [
            (BallColor.Green, content.Load<Texture2D>("balls/green")),
            (BallColor.Blue, content.Load<Texture2D>("balls/blue")),
            (BallColor.Purple, content.Load<Texture2D>("balls/purple")),
            (BallColor.Red, content.Load<Texture2D>("balls/red")),
            (BallColor.Yellow, content.Load<Texture2D>("balls/yellow"))
        ];
        foreach (var sprite in textures)
            SpritePixelCache.Get(sprite.Texture);
        return textures;
    }
}
