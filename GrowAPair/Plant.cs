using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

namespace GrowAPair;

public enum PlantType
{
    RegularAuraFruit,
    BigAuraFruit,
}

public class Plant
{
    private readonly AnimatedSprite _sprite;

    public PlantType Type { get; }

    public bool IsFullyGrown => _sprite.IsFinished;

    public Plant(TextureAtlas atlas, PlantType type, Vector2 scale)
    {
        Type = type;
        _sprite = atlas.CreateAnimatedSprite(AnimationName(type));
        _sprite.Scale = scale;
    }

    private static string AnimationName(PlantType type) => type switch
    {
        PlantType.BigAuraFruit => "big-aura-fruit",
        _ => "regular-aura-fruit",
    };

    public void Update(GameTime gameTime)
    {
        _sprite.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        _sprite.Draw(spriteBatch, position);
    }
}
