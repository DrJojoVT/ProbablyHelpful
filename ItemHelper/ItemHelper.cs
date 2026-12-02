using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ProbablyHelpful
{
    public abstract partial class ProbablyHelpfulItem
    {
        public ProbablyHelpfulTagCollection Tag;
        public abstract string ItemIdBase { get; }
        public abstract string ModId { get; }
        public virtual string ItemId => $"{ModId}.{ItemIdBase}";
        private GameItem _gameItem;
        public GameItem GameItem => _gameItem;
        public CustomInspectionUI inspectionUISmall;
        public CustomInspectionUI inspectionUILarge;

        public ProbablyHelpfulItem()
        {
            Tag = new ProbablyHelpfulTagCollection(this);
        }
        public virtual void Initialize()
        {
            Customize();
        }
        public virtual void Customize() { }
        public virtual void CustomizeLate() { }

        public GameItem Build()
        {
            _gameItem = ItemDirectory.CreateEmptyItem(ItemId);
            _gameItem.SetSpriteAndShapeFromMod(ModId, ItemIdBase);
            try
            {
                Initialize();
                if (this is IProbablyHelpfulContainer container)
                {
                    container.InitializeContainer();
                }
                if (this is IProbablyHelpfulInspectionItem inspectionItem)
                {
                    inspectionItem.InitializeInspection();
                }
                if (this is IProbablyHelpfulLiquidContainer liquidContainer)
                {
                    liquidContainer.InitializeLiquidContainer();
                }
                if (this is IProbablyHelpfulMachine machineItem)
                {
                    machineItem.InitializeMachine();
                }
                CustomizeLate();
                return _gameItem;
            } catch (Exception ex)
            {
                ProbablyHelpful.Logger.Log($"Error building item {ItemId}: {ex}");
                ProbablyHelpful.Logger.Log(ex.InnerException);
            }
            finally
            { }
            return _gameItem;
        }

        public virtual void Register() { }

        public void SetSprite(string spriteKey)
        {
            GameItem.SetSpriteAndShapeFromMod(ModId, spriteKey);
        }

        public void SetName(string name)
        {
            GameItem.name = name;
        }

        public string Locale(string key)
        {
            return ModHelper.GetLocalized(ModId, key);
        }

        public void SetNameLocalized()
        {
            SetName(Locale(ItemIdBase + "_name"));
        }

        public void SetDescription(string desc)
        {
            GameItem.shortDescription = desc;
        }

        public void SetDescriptionLocalized()
        {
            SetDescription(Locale(ItemIdBase + "_description"));
        }

        public void SetValue(int value)
        {
            GameItem.SetValue(value);
        }

        public void SetManufacturer(string manufacturer)
        {
            GameItem.EnableManufacturer(manufacturer);
        }
        public void SetManufacturerPastel() => SetManufacturer("pastel");
        public void SetManufacturerCarmicheal() => SetManufacturer("carmicheal");
        public void SetManufacturerDavre() => SetManufacturer("davre");
        public void SetManufacturerMNSL() => SetManufacturer("mnsl");
        public void SetManufacturerEminence() => SetManufacturer("eminence");
        public void SetManufacturerEnimence() => SetManufacturer("enimence");
        public void SetManufacturerRepublic() => SetManufacturer("republic");
        public void SetManufacturerRepublicNavy() => SetManufacturer("republic_navy");
        public void SetManufacturerNeural() => SetManufacturer("neural");
        public void SetManufacturerWatch() => SetManufacturer("watch");
        public void SetManufacturerFront() => SetManufacturer("front");
        public void SetManufacturerSokolov() => SetManufacturer("sokolov");
        public void SetManufacturerVision() => SetManufacturer("vision");
        public void SetManufacturerZhonghua() => SetManufacturer("zhonghua");
        public void SetManufacturerSpacer() => SetManufacturer("spacer");
        public void SetManufacturerMeridian() => SetManufacturer("meridian");
        public void SetManufacturerEchelon() => SetManufacturer("echelon");
        public void SetManufacturerBlueshield() => SetManufacturer("blueshield");
        public void SetManufacturerFrontier() => SetManufacturer("frontier");
        public void SetManufacturerAshvins() => SetManufacturer("ashvins");
        public void SetManufacturerSolana() => SetManufacturer("solana");
        public void SetManufacturerAlison() => SetManufacturer("alison");
        public void SetManufacturerHarveyBee() => SetManufacturer("harvey_bee");
        public void SetManufacturerGeorgio() => SetManufacturer("georgio");
        

        public void SetShape(GridShapeBuilder shape)
        {
            GameItem.SetShape(shape);
            if (GameItem is GameItemElement element)
            {
                element.background.image.alphaHitTestMinimumThreshold = 0f;
                element.fakeBackground.image.alphaHitTestMinimumThreshold = 0f;
            }
        }

        public void SetSolidShape(int width, int height)
        {
            SetShape(new GridShapeBuilder().SetDataFill(width, height));
        }

        public void Revalidate(GameItem item)
        {
            item.ValidateShapeState();
        }
        public static void ClearTags(GameItem item)
        {
            foreach (string tag in item.state.dict.Keys.ToList())
            item.DisableTag(tag, skipValidate: true);
        }
    }
}
