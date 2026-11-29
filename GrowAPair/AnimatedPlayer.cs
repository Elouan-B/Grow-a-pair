using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace GrowAPair;

public class AnimatedPlayer : Player
{
    private readonly Animation _idleAnimation;
    private readonly Animation _walkAnimation;
    private bool _movedThisFrame;

    public AnimatedPlayer(TextureAtlas atlas, Vector2 position, float scale = 4f, float speed = 200f)
        : base(atlas, position, scale, speed)
    {
        _idleAnimation = atlas.GetAnimation("farmer-idle");
        _walkAnimation = atlas.GetAnimation("farmer-walk");
    }

    protected override void Move(Vector2 direction, GameTime gameTime)
    {
        _movedThisFrame = true;
        base.Move(direction, gameTime);
    }

    public override void Update(GameTime gameTime)
    {
        Animation target = _movedThisFrame ? _walkAnimation : _idleAnimation;

        if (_sprite.Animation != target)
            _sprite.Animation = target;

        _movedThisFrame = false;
        base.Update(gameTime);
    }
}
