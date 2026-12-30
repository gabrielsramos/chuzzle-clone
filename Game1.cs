using ChuzzleClone.GameScripts.Scenes;
using Microsoft.Xna.Framework;
using mgcore.Scenes;

namespace ChuzzleClone;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;

    /// <summary>Owns the scenes; disposed with the game's components.</summary>
    public SceneManager Scenes { get; private set; } = null!;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.ApplyChanges();
        
        Window.Title = "Chuzzle Clone";
        
        Content.RootDirectory = "Content";

        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        Scenes = new SceneManager(this) { ScriptsFolder = "GameScripts/Scenes" };
        Components.Add(Scenes);
        Scenes.Switch<GameplayScene>();
        base.Initialize();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.DimGray);
        base.Draw(gameTime);
    }
}
