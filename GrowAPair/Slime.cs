using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

namespace GrowAPair;

public class Slime
{
    private readonly AnimatedSprite _sprite;

    public Vector2 Position { get; set; }
    public float Speed { get; set; }

    public float Width => _sprite.Width;
    public float Height => _sprite.Height;
    public Vector2 Center => Position + new Vector2(_sprite.Width / 2f, _sprite.Height / 2f);
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, (int)_sprite.Width, (int)_sprite.Height);

    public Slime(TextureAtlas atlas, Vector2 position, float scale = 4f, float speed = 90f)
    {
        _sprite = atlas.CreateAnimatedSprite("slime-move");
        _sprite.Scale = new Vector2(scale, scale);
        Position = position;
        Speed = speed;
    }

    public void Update(GameTime gameTime, Vector2 target)
    {
        _sprite.Update(gameTime);

        Vector2 toTarget = target - Center;
        if (toTarget.LengthSquared() < 1f)
            return;

        toTarget.Normalize();
        _sprite.Effects = toTarget.X < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Position += toTarget * Speed * dt;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, Position);
    }
}
