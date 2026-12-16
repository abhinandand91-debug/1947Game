// Author:  Abhinandan Dharmadhikari
// Created: 2026-10-16

using System;
using UnityEngine;

/// <summary>
/// Draws the pickup and shield sprites at runtime, so the game needs no extra art for them.
/// </summary>
public static class PickupSprites
{
    private const int Size = 64;

    private static Sprite _heart;
    private static Sprite _shield;
    private static Sprite _bomb;
    private static Sprite _ring;

    public static Sprite Heart
    {
        get
        {
            if (_heart == null)
            {
                _heart = Create(HeartPixel);
            }

            return _heart;
        }
    }

    public static Sprite Shield
    {
        get
        {
            if (_shield == null)
            {
                _shield = Create(ShieldPixel);
            }

            return _shield;
        }
    }

    public static Sprite Bomb
    {
        get
        {
            if (_bomb == null)
            {
                _bomb = Create(BombPixel);
            }

            return _bomb;
        }
    }

    /// <summary>A translucent bubble used as the aura around a shielded player.</summary>
    public static Sprite Ring
    {
        get
        {
            if (_ring == null)
            {
                _ring = Create(RingPixel);
            }

            return _ring;
        }
    }

    private static Sprite Create(Func<float, float, Color> pixel)
    {
        Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int row = 0; row < Size; row++)
        {
            for (int column = 0; column < Size; column++)
            {
                // Coordinates run from -1 to 1 with y pointing up
                texture.SetPixel(column, row, pixel((column + 0.5f) / Size * 2f - 1f, (row + 0.5f) / Size * 2f - 1f));
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size);
    }

    private static Color HeartPixel(float xPosition, float yPosition)
    {
        float hx = xPosition * 1.25f;
        float hy = yPosition * 1.25f + 0.1f;
        float heartCurve = Mathf.Pow(hx * hx + hy * hy - 1f, 3f) - hx * hx * hy * hy * hy;
        if (heartCurve > 0f)
        {
            return Color.clear;
        }
        bool highlight = xPosition < -0.2f && yPosition > 0.2f && xPosition > -0.6f && yPosition < 0.6f;
        return highlight ? new Color(1f, 0.6f, 0.7f) : new Color(1f, 0.25f, 0.4f);
    }

    private static Color ShieldPixel(float xPosition, float yPosition)
    {
        float radius = Mathf.Sqrt(xPosition * xPosition + yPosition * yPosition);
        if (radius > 0.92f)
        {
            return Color.clear;
        }
        if (radius > 0.78f)
        {
            return Color.white;
        }
        return Color.Lerp(new Color(0.2f, 0.55f, 1f), new Color(0.5f, 0.85f, 1f), (yPosition + 1f) * 0.5f);
    }

    private static Color BombPixel(float xPosition, float yPosition)
    {
        float radius = Mathf.Sqrt(xPosition * xPosition + yPosition * yPosition);
        float fuse = Mathf.Sqrt((xPosition - 0.45f) * (xPosition - 0.45f) + (yPosition - 0.55f) * (yPosition - 0.55f));
        if (fuse < 0.2f)
        {
            return new Color(1f, 0.9f, 0.2f);
        }
        if (radius > 0.85f)
        {
            return Color.clear;
        }
        if (radius > 0.7f)
        {
            return new Color(1f, 0.5f, 0.1f);
        }
        return new Color(0.12f, 0.12f, 0.18f);
    }

    private static Color RingPixel(float xPosition, float yPosition)
    {
        float radius = Mathf.Sqrt(xPosition * xPosition + yPosition * yPosition);
        if (radius > 0.97f)
        {
            return Color.clear;
        }
        if (radius > 0.88f)
        {
            return new Color(0.6f, 0.9f, 1f, 0.9f);
        }
        return new Color(0.3f, 0.7f, 1f, 0.15f);
    }
}
