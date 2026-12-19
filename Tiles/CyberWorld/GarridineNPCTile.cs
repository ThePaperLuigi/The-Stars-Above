using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Enums;
using System;
using ReLogic.Content;
using Terraria.Localization;
using StarsAbove.Utilities;
using StarsAbove.Items.Placeable.CyberWorld;
using StarsAbove.Items.Consumables;
using StarsAbove.Items.Materials;
using StarsAbove.Items.Consumables.CyberWorld;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;
using StarsAbove.Items.Memories;

namespace StarsAbove.Tiles.CyberWorld
{
    // Common code for a Master Mode boss relic
    // Contains comments for optional Item.placeStyle handling if you wish to add more relics but use the same tile type (then it would be wise to name this class something more generic like BossRelic)
    // And in case of wanting to add more relics but not wanting to go the optional way, scroll down to the bottom of the file
    public class GarridineNPCTile : ModTile
    {
        public const int FrameWidth = 18 * 3;
        public const int FrameHeight = 18 * 4;
        public const int HorizontalFrames = 1;
        public const int VerticalFrames = 1; // Optional: Increase this number to match the amount of relics you have on your extra sheet, if you choose to go the Item.placeStyle way

        public Asset<Texture2D> RelicTexture;

        // Every relic has its own extra floating part, should be 50x50. Optional: Expand this sheet if you want to add more, stacked vertically
        // If you do not go the optional way, and you extend from this class, you can override this to point to a different texture
        public virtual string RelicTextureName => "StarsAbove/Tiles/CyberWorld/GarridineNPCTile";

        // All relics use the same pedestal texture, this one is copied from vanilla
        public override string Texture => "StarsAbove/Tiles/CyberWorld/HologramPlinthSmall";

        public override void Load()
        {
            if (!Main.dedServ)
            {
                // Cache the extra texture displayed on the pedestal
                RelicTexture = ModContent.Request<Texture2D>(RelicTextureName);
            }
        }

        public override void Unload()
        {
            // Unload the extra texture displayed on the pedestal
            RelicTexture = null;
        }
        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            return false;
        }
        public override void SetStaticDefaults()
        {
            //Main.tileShine[Type] = 400; // Responsible for golden particles
            Main.tileFrameImportant[Type] = true; // Any multitile requires this
            TileID.Sets.InteractibleByNPCs[Type] = true; // Town NPCs will palm their hand at this tile

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4); // Relics are 3x4
            TileObjectData.newTile.LavaDeath = false; // Does not break when lava touches it
            TileObjectData.newTile.DrawYOffset = 2; // So the tile sinks into the ground
            TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft; // Player faces to the left
            TileObjectData.newTile.StyleHorizontal = false; // Based on how the alternate sprites are positioned on the sprite (by default, true)

            // Optional: If you decide to make your tile utilize different styles through Item.placeStyle, you need these, aswell as the code in SetDrawPositions
            // TileObjectData.newTile.StyleWrapLimitVisualOverride = 2;
            // TileObjectData.newTile.StyleMultiplier = 2;
            // TileObjectData.newTile.StyleWrapLimit = 2;
            // TileObjectData.newTile.styleLineSkipVisualOverride = 0;

            // Register an alternate tile data with flipped direction
            TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile); // Copy everything from above, saves us some code
            TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight; // Player faces to the right
            TileObjectData.addAlternate(1);

            // Register the tile data itself
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(233, 207, 94), CreateMapEntryName());
        }
        public override bool RightClick(int i, int j)
        {
            InteractWithHologramNPCs("Garridine");
            return true;
        }
        public override bool CanExplode(int i, int j)
        {
            return false;
        }
        public override bool CanReplace(int i, int j, int tileTypeBeingPlaced)
        {
            return false;
        }
        public static void InteractWithHologramNPCs(string NPCName)
        {
            var player = Main.LocalPlayer.GetModPlayer<StarsAbovePlayer>();
            if (player.andyerQuestProgress == 0)
            {
                if (player.andyerIntroDialogue == 0)
                {
                    player.andyerIntroDialogue = 1;
                    player.andyerQuestProgress = 1;
                    if (player.chosenStarfarer == 1)
                    {
                        player.sceneID = 25;
                        StartVNDialogue(player);

                    }
                    else if (player.chosenStarfarer == 2)
                    {
                        player.sceneID = 26;
                        StartVNDialogue(player);

                    }

                }
            }
            else
            {
                if(NPCName == "Andyer")
                {
                    if (player.andyerQuestProgress == 1)
                    {
                        //Andyer gives you the monitor and tells you to use it.
                        Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_GiftOrReward(), ModContent.ItemType<HardlightMonitor>());
                        if (player.chosenStarfarer == 1)
                        {
                            player.sceneID = 28;
                            StartVNDialogue(player);

                        }
                        else if (player.chosenStarfarer == 2)
                        {
                            player.sceneID = 29;
                            StartVNDialogue(player);

                        }
                        player.andyerQuestProgress++;
                    }
                    else if (player.andyerQuestProgress == 2)
                    {
                        //This is where he reminds you to use the monitor. In the confluxes, if progress is 2, its set to 3
                        player.sceneID = 31;
                        StartVNDialogue(player);
                    }
                    else if (player.andyerQuestProgress == 3)
                    {
                        //Quest finishes. He gives you the attire for you to craft
                        player.sceneID = 30;
                        Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_GiftOrReward(), ModContent.ItemType<RenegadeTechnomancerSynthweavePrecursor>());
                        player.andyerQuestProgress++;
                        StartVNDialogue(player);
                    }
                    else if (player.andyerHallowDialogue == 2 && player.andyerStellaglyphQuestProgress == 0)
                    {
                        if (player.chosenStarfarer == 1)
                        {
                            player.sceneID = 43;
                            StartVNDialogue(player);
                        }
                        else if (player.chosenStarfarer == 2)
                        {
                            player.sceneID = 44;
                            StartVNDialogue(player);
                        }
                    }
                    else if (player.andyerStellaglyphQuestProgress == 1)
                    {
                        player.sceneID = 45;
                        StartVNDialogue(player);
                    }
                    else if (player.andyerStellaglyphQuestProgress == 2)
                    {
                        if (player.chosenStarfarer == 1)
                        {
                            player.sceneID = 46;
                            StartVNDialogue(player);
                        }
                        else if (player.chosenStarfarer == 2)
                        {
                            player.sceneID = 47;
                            StartVNDialogue(player);
                        }
                    }
                    else if (player.andyerStellaglyphQuestProgress == 3)
                    {
                        player.sceneID = 48;
                        StartVNDialogue(player);
                    }
                    else
                    {
                        //End of questline idle dialogue.
                        player.sceneID = 32;
                        StartVNDialogue(player);

                    }
                }
                else
                {
                    if(player.andyerQuestProgress == 4)
                    {
                        player.sceneID = 33;
                        Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_GiftOrReward(), ModContent.ItemType<GarridineGadget>());

                        StartVNDialogue(player);
                        player.andyerQuestProgress++;
                        return;

                    }
                    else if(player.andyerQuestProgress >= 5)
                    {
                        if(player.hardlight >= 1000)
                        {
                            player.sceneID = 34;
                            StartVNDialogue(player);
                            return;
                        }
                        else
                        {
                            Main.NewText(LangHelper.GetTextValue("Common.HardlightNotEnoughGarridine"));
                            player.sceneID = 27;
                            StartVNDialogue(player);
                        }
                       

                    }
                    
                }
                
            }
            
        }

        private static void StartVNDialogue(StarsAbovePlayer player)
        {
            player.dialogueScrollTimer = 0;
            player.dialogueScrollNumber = 0;
            player.sceneProgression = 0;
            player.VNDialogueActive = true;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            // This code here infers the placeStyle the tile was placed with. Only required if you go the Item.placeStyle approach. You just need Item.NewItem otherwise
            // The placeStyle calculated here corresponds to whatever placeStyle you specified on your items that place this tile (Either through Item.placeTile or Item.DefaultToPlacableTile)
            int placeStyle = frameX / FrameWidth;

            int itemType = 0;
            itemType = ModContent.ItemType<HologramPlinthDrink>();


            if (itemType > 0)
            {
                // Spawn the item
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, itemType);
            }
        }
        public override bool CreateDust(int i, int j, ref int type)
        {
            return false;
        }

        public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
        {
            // Only required If you decide to make your tile utilize different styles through Item.placeStyle

            // This preserves its original frameX/Y which is required for determining the correct texture floating on the pedestal, but makes it draw properly
            tileFrameX %= FrameWidth; // Clamps the frameX
            tileFrameY %= FrameHeight * 2; // Clamps the frameY (two horizontally aligned place styles, hence * 2)
        }

        public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
        {
            // Since this tile does not have the hovering part on its sheet, we have to animate it ourselves
            // Therefore we register the top-left of the tile as a "special point"
            // This allows us to draw things in SpecialDraw


            if (drawData.tileFrameX % FrameWidth == 0 && drawData.tileFrameY % FrameHeight == 0)
            {
                Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
            }



        }

        public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
        {
            // This is lighting-mode specific, always include this if you draw tiles manually
            Vector2 offScreen = new Vector2(Main.offScreenRange);
            if (Main.drawToScreen)
            {
                offScreen = Vector2.Zero;
            }

            // Take the tile, check if it actually exists
            Point p = new Point(i, j);
            Tile tile = Main.tile[p.X, p.Y];
            if (tile == null || !tile.HasTile)
            {
                return;
            }

            // Get the initial draw parameters
            Texture2D texture = RelicTexture.Value;

            int frameY = tile.TileFrameX / FrameWidth; // Picks the frame on the sheet based on the placeStyle of the item
            Rectangle frame = texture.Frame(HorizontalFrames, VerticalFrames, 0, frameY);

            Vector2 origin = frame.Size() / 2f;
            Vector2 worldPos = p.ToWorldCoordinates(24f, 104f);

            Color color = Color.White;

            bool direction = tile.TileFrameY / FrameHeight != 0; // This is related to the alternate tile data we registered before
            SpriteEffects effects = direction ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            // Some math magic to make it smoothly move up and down over time
            const float TwoPi = (float)Math.PI * 2f;
            float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 6f);
            Vector2 drawPos = worldPos + offScreen - Main.screenPosition + new Vector2(0f, -70f) + new Vector2(0f, offset * 4f);

            // Draw the main texture
            spriteBatch.Draw(texture, drawPos, frame, color, 0f, origin, 1f, effects, 0f);

            // Draw the periodic glow effect
            float scale = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 2f) * 0.3f + 0.7f;
            Color effectColor = color;
            effectColor.A = 0;
            effectColor = effectColor * 0.1f * scale;
            for (float num5 = 0f; num5 < 1f; num5 += 355f / (678f * (float)Math.PI))
            {
                spriteBatch.Draw(texture, drawPos + (TwoPi * num5).ToRotationVector2() * (6f + offset * 2f), frame, effectColor, 0f, origin, 1f, effects, 0f);
            }
        }
    }
}