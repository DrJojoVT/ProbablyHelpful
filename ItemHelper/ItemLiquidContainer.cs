

using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProbablyHelpful
{
    public interface IProbablyHelpfulLiquidContainer
    {
        virtual int LiquidCapacity => 0;
        public void InitializeLiquidContainer()
        {
            if (this is not ProbablyHelpfulItem helper) return;
            var item = helper.GameItem;
            WaterHelper.InitLiquidContainerItem(item, LiquidCapacity, (int) item.GetValue());
            CustomizeLiquidContainer();
        }

        public void CustomizeLiquidContainer() { }

        public void AutoModifySprite()
        {
            ModifySpriteFromLiquidContainer((item) =>
            {
                var modifiers = new List<ItemSpriteModifier>();
                if (this is not ProbablyHelpfulItem helper) return modifiers;

                var water       = WaterHelper.GetCurrentCapacity(item);
                var level       = SpriteHelper.MapCapacity(water);
                if (level == "0") return default;
                var hex         = WaterHelper.GetLiquidContainerColor(item);
                var color       = Liquid.GetColorBase(hex);
                var realColor   = MetaHelper.HexToColor(hex);
                var modId       = helper.ModId;
                var snLevel     = $"{helper.ItemIdBase}_{color}_{level}";
                var spLevel     = CustomUIManager.Instance.GetModSprite(modId, snLevel);
                var snHiL       = $"{helper.ItemIdBase}_hl_{level}";
                var spHiL       = CustomUIManager.Instance.GetModSprite(modId, snHiL);
                var pos         = Vector2.zero;

                if (spLevel != null)
                {
                    modifiers.Add(new ItemSpriteModifier(spLevel, pos, color: realColor));
                }
                if (spHiL != null)
                {
                    modifiers.Add(new ItemSpriteModifier(spHiL, pos));
                }
                return modifiers;
            });
        }

        public void ModifySpriteFromLiquidContainer(Func<GameItem, List<ItemSpriteModifier>> modifierFunc)
        {
            if (!(this is ProbablyHelpfulItem helper)) return;
            GameItem item = helper.GameItem;
            var previous = item.getItemSpriteModifierForItemFunc;
            item.getItemSpriteModifierForItemFunc = (self) =>
            {
                var modifiers = new List<ItemSpriteModifier>();
                if (previous != null)
                {
                    modifiers.AddRange(previous(self));
                }

                if (modifierFunc != null)
                {
                    var extraModifiers = modifierFunc(self);
                    if (extraModifiers != null)
                    {
                        modifiers.AddRange(extraModifiers);
                    }
                }
                return modifiers;
            };
        }
    }
}
