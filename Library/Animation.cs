using System;
using System.Collections.Generic;

namespace MonoGameLibrary.Graphics;

public class Animation
{
    public List<TextureRegion> Frames { get; set; }

    public TimeSpan Delay { get; set; }

    public bool IsLooping { get; set; } = true;

    public Animation()
    {
        Frames = new List<TextureRegion>();
        Delay = TimeSpan.FromMilliseconds(100);
    }

    public Animation(List<TextureRegion> frames, TimeSpan delay, bool isLooping = true)
    {
        Frames = frames;
        Delay = delay;
        IsLooping = isLooping;
    }
}
