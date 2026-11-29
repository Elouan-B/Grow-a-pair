using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Graphics;

namespace GrowAPair;

public class Tilemap
{
    private TextureAtlas _atlas;
    private Sprite _dirt;
    private Plant[,] _plants;
    private Random _random = new();
    public int Columns { get; }
    public int Rows { get; }
    public Vector2 Position { get; set; }
    public float BigFruitChance { get; set; } = 0.042f;
    public float TileWidth => _dirt.Width;
    public float TileHeight => _dirt.Height;

    public Tilemap(TextureAtlas atlas, int columns, int rows, float scale = 4f)
    {
        _atlas = atlas;
        _dirt = atlas.CreateSprite("dirt");
        _dirt.Scale = new Vector2(scale, scale);

        Columns = columns;
        Rows = rows;
        _plants = new Plant[columns, rows];
    }

    public bool TryGetTile(Vector2 worldPosition, out int col, out int row)
    {
        Vector2 local = worldPosition - Position;
        col = (int)MathF.Floor(local.X / TileWidth);
        row = (int)MathF.Floor(local.Y / TileHeight);
        return col >= 0 && col < Columns && row >= 0 && row < Rows;
    }

    public void PlantAt(Vector2 worldPosition)
    {
        if (!TryGetTile(worldPosition, out int col, out int row) || _plants[col, row] != null)
            return;

        PlantType type = _random.NextSingle() < BigFruitChance ? PlantType.BigAuraFruit : PlantType.RegularAuraFruit;
        _plants[col, row] = new Plant(_atlas, type, _dirt.Scale);
    }

    public int HarvestAt(Vector2 worldPosition)
    {
        if (!TryGetTile(worldPosition, out int col, out int row))
            return 0;

        Plant plant = _plants[col, row];
        if (plant == null)
            return 0;

        _plants[col, row] = null;
        if (!plant.IsFullyGrown)
            return 0;

        return plant.Type == PlantType.BigAuraFruit ? 5 : 1;
    }

    public void Update(GameTime gameTime)
    {
        foreach (Plant plant in _plants)
            plant?.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                Vector2 tilePosition = Position + new Vector2(col * TileWidth, row * TileHeight);
                Plant plant = _plants[col, row];
                if (plant == null)
                    _dirt.Draw(spriteBatch, tilePosition);
                else
                    plant.Draw(spriteBatch, tilePosition);
            }
        }
    }
}
