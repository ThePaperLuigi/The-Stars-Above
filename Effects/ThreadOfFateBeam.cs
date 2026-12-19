using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace StarsAbove.Effects
{
    internal static class ThreadOfFateBeam
    {
        internal static void DrawRedIndicator(Vector2 start, Vector2 end, float charge)
        {
            const int screenMargin = 128;
            Vector2 viewPosition = Main.Camera.ScaledPosition;
            Vector2 viewSize = Main.Camera.ScaledSize;
            Rectangle view = new Rectangle((int)viewPosition.X - screenMargin, (int)viewPosition.Y - screenMargin,
                (int)viewSize.X + screenMargin * 2, (int)viewSize.Y + screenMargin * 2);
            float startDistance = 0f;
            float endDistance = 0f;
            if ((!view.Contains((int)start.X, (int)start.Y) &&
                !Collision.CheckAABBvLineCollision(view.TopLeft(), view.Size(), start, end, 2f, ref startDistance)) ||
                (!view.Contains((int)end.X, (int)end.Y) &&
                !Collision.CheckAABBvLineCollision(view.TopLeft(), view.Size(), end, start, 2f, ref endDistance)))
            {
                return;
            }

            Vector2 direction = Vector2.Normalize(end - start);
            start += direction * startDistance;
            end -= direction * endDistance;
            float scale = 0.1f * MathF.Pow(1.004f, 150f * charge);
            Utils.DrawLaser(Main.spriteBatch, ModContent.Request<Texture2D>("StarsAbove/Effects/ThreadOfFateBeam").Value,
                start - Main.screenPosition, end - Main.screenPosition, new Vector2(scale), RedLaser);
        }

        private static void RedLaser(int stage, Vector2 currentPosition, float distanceLeft, Rectangle lastFrame, out float distCovered, out Rectangle frame, out Vector2 origin, out Color color)
        {
            FrameLaser(stage, out distCovered, out frame, out origin);
            color = frame == Rectangle.Empty ? Color.Transparent : new Color(255, 55, 73);
        }

        internal static void FrameLaser(int stage, out float distCovered, out Rectangle frame, out Vector2 origin)
        {
            if (stage == 0)
            {
                distCovered = 33f;
                frame = new Rectangle(0, 0, 16, 16);
                origin = frame.Size() / 2f;
                return;
            }
            if (stage == 1)
            {
                frame = new Rectangle(0, 16, 16, 16);
                distCovered = frame.Height;
                origin = new Vector2(frame.Width / 2, 0f);
                return;
            }
            if (stage == 2)
            {
                distCovered = 22f;
                frame = new Rectangle(0, 24, 16, 16);
                origin = new Vector2(frame.Width / 2, 1f);
                return;
            }
            distCovered = 0f;
            frame = Rectangle.Empty;
            origin = Vector2.Zero;
        }
    }
}
