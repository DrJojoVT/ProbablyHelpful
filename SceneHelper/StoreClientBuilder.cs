using System;
using System.Linq;
using UnityEngine;

namespace ProbablyHelpful
{
    public sealed class StoreClientBuilder
    {
        private readonly StoreClient _client;

        private bool _addBasicDialog = true;
        // private bool _completeClientCreation = true;
        // private bool _ignoreExposeFunc;

        public StoreClient Client => _client;

        public StoreClientBuilder()
        {
            _client = new StoreClient();
        }
        
        public StoreClientBuilder Identifier(string identifier)
        {
            _client.identifier = identifier;
            return this;
        }
        
        public StoreClientBuilder DisplayName(string displayName)
        {
            _client.displayName = displayName;
            return this;
        }
        
        public StoreClientBuilder LocalizedDisplayName(string localizedClientNameKey)
        {
            return DisplayName(LocHelper.GetLocalizedClientName(localizedClientNameKey));
        }
        
        public StoreClientBuilder Faction(string factionId)
        {
            _client.clientFaction = factionId;
            return this;
        }
        
        public StoreClientBuilder Sprite(string spriteName)
        {
            _client.spriteName = spriteName;
            return this;
        }
        
        public StoreClientBuilder Sprite(string spriteName, string modId)
        {
            EnsureClientSpriteRegistered(spriteName, modId);
            _client.spriteName = spriteName;
            return this;
        }
        private static void EnsureClientSpriteRegistered(string spriteKey, string modId)
        {
            if (SpriteDict.Instance?.spriteDictionary == null)
            {
                return;
            }
            if (SpriteDict.Instance.spriteDictionary.ContainsKey(spriteKey))
            {
                return;
            }

            LoadedMod loadedMod = ModLoader.Mods.FirstOrDefault(m => m?.Manifest?.ID == modId);
            if (loadedMod == null)
            {
                Debug.LogWarning($"[TestMod] Could not register client sprite '{spriteKey}': mod '{modId}' not found.");
                return;
            }

            if (!loadedMod.Sprites.TryGetValue(spriteKey, out Sprite sprite) || sprite == null)
            {
                Debug.LogWarning($"[TestMod] Could not register client sprite '{spriteKey}': not found in mod sprites. Place '{spriteKey}.png' under Textures/Items in the mod folder.");
                return;
            }

            sprite.name = spriteKey;
            SpriteDict.Instance.spriteDictionary[spriteKey] = sprite;
        }

        #region Random Sprite Helpers
        public StoreClientBuilder RandomUpperSprite() => Sprite(SpriteDict.GetRandomUpperSpriteName());
        public StoreClientBuilder RandomUpperMaleSprite() => Sprite(SpriteDict.GetRandomUpperMaleSpriteName());
        public StoreClientBuilder RandomUpperFemaleSprite() => Sprite(SpriteDict.GetRandomUpperFemaleSpriteName());
        public StoreClientBuilder RandomShadySprite() => Sprite(SpriteDict.GetRandomShadySpriteName());
        public StoreClientBuilder RandomBlackShadyMaleSprite() => Sprite(SpriteDict.GetRandomBMMaleSpriteName());
        public StoreClientBuilder RandomBlackShadyFemaleSprite() => Sprite(SpriteDict.GetRandomBMFemaleSpriteName());
        public StoreClientBuilder RandomRevolutionarySprite() => Sprite(SpriteDict.GetRandomRevSpriteName());
        public StoreClientBuilder RandomRevolutionaryFemaleSprite() => Sprite(SpriteDict.GetRandomRevFemaleSpriteName());
        public StoreClientBuilder RandomRevolutionaryMaleSprite() => Sprite(SpriteDict.GetRandomRevMaleSpriteName());
        public StoreClientBuilder RandomLowerSprite() => Sprite(SpriteDict.GetRandomLowerLevelSpriteName());
        public StoreClientBuilder RandomLowerMaleSprite() => Sprite(SpriteDict.GetRandomLowerMaleSpriteName());
        public StoreClientBuilder RandomLowerFemaleSprite() => Sprite(SpriteDict.GetRandomLowerFemaleSpriteName());
        public StoreClientBuilder RandomScavengerSprite() => Sprite(SpriteDict.GetRandomScavSpriteName());
        public StoreClientBuilder RandomScavengerMaleSprite() => Sprite(SpriteDict.GetRandomScavMaleSpriteName());
        public StoreClientBuilder RandomScavengerFemaleSprite() => Sprite(SpriteDict.GetRandomScavFemaleSpriteName());
        public StoreClientBuilder RandomSecuritySprite() => Sprite(SpriteDict.GetRandomSecSpriteName());
        public StoreClientBuilder RandomSecurityMaleSprite() => Sprite(SpriteDict.GetRandomSecMaleSpriteName());
        public StoreClientBuilder RandomSecurityFemaleSprite() => Sprite(SpriteDict.GetRandomSecFemaleSpriteName());
        public StoreClientBuilder RandomSecurityCorpSprite() => Sprite(SpriteDict.GetRandomSecCorpoSpriteName());
        public StoreClientBuilder RandomSecurityCorpMaleSprite() => Sprite(SpriteDict.GetRandomSecCorpoMaleSpriteName());
        public StoreClientBuilder RandomSecurityCorpFemaleSprite() => Sprite(SpriteDict.GetRandomSecCorpoFemaleSpriteName());
        public StoreClientBuilder RandomFarmerSprite() => Sprite(SpriteDict.GetRandomFarmerSpriteName());
        public StoreClientBuilder RandomFarmerMaleSprite() => Sprite(SpriteDict.GetRandomFarmerMaleSpriteName());
        public StoreClientBuilder RandomFarmerFemaleSprite() => Sprite(SpriteDict.GetRandomFarmerFemaleSpriteName());
        public StoreClientBuilder RandomChefSprite() => Sprite(SpriteDict.GetRandomChefSpriteName());
        public StoreClientBuilder RandomChefMaleSprite() => Sprite(SpriteDict.GetRandomChefMaleSpriteName());
        public StoreClientBuilder RandomChefFemaleSprite() => Sprite(SpriteDict.GetRandomChefFemaleSpriteName());
        public StoreClientBuilder RandomMedicalSprite() => Sprite(SpriteDict.GetRandomMedSpriteName());
        public StoreClientBuilder RandomMedicalMaleSprite() => Sprite(SpriteDict.GetRandomMedMaleSpriteName());
        public StoreClientBuilder RandomMedicalFemaleSprite() => Sprite(SpriteDict.GetRandomMedFemaleSpriteName());
        public StoreClientBuilder RandomEngineerSprite() => Sprite(SpriteDict.GetRandomEngSpriteName());
        public StoreClientBuilder RandomEngineerMaleSprite() => Sprite(SpriteDict.GetRandomEngMaleSpriteName());
        public StoreClientBuilder RandomEngineerFemaleSprite() => Sprite(SpriteDict.GetRandomEngFemaleSpriteName());
        public StoreClientBuilder RandomMinerSprite() => Sprite(SpriteDict.GetRandomMinerSpriteName());
        public StoreClientBuilder RandomMercenarySprite() => Sprite(SpriteDict.GetRandomMercSpriteName());
        public StoreClientBuilder RandomMercenaryMaleSprite() => Sprite(SpriteDict.GetRandomMercMale());
        public StoreClientBuilder RandomMercenaryFemaleSprite() => Sprite(SpriteDict.GetRandomMercFemale());
        public StoreClientBuilder RandomScienceSprite() => Sprite(SpriteDict.GetRandomSciSpriteName());
        public StoreClientBuilder RandomScienceMaleSprite() => Sprite(SpriteDict.GetRandomSciMaleSpriteName());
        public StoreClientBuilder RandomScienceFemaleSprite() => Sprite(SpriteDict.GetRandomSciFemaleSpriteName());
        public StoreClientBuilder RandomSecurityOfficerSprite() => Sprite(SpriteDict.GetRandomSecOffSpriteName());
        public StoreClientBuilder RandomSecurityOfficerMaleSprite() => Sprite(SpriteDict.GetRandomSecOffMaleSpriteName());
        public StoreClientBuilder RandomSecurityOfficerFemaleSprite() => Sprite(SpriteDict.GetRandomSecOffFemaleSpriteName());
        public StoreClientBuilder RandomAugLowerSprite() => Sprite(SpriteDict.GetRandomAugLowerSpriteName());
        public StoreClientBuilder RandomAugLowerMaleSprite() => Sprite(SpriteDict.GetRandomAugLowerMaleSpriteName());
        public StoreClientBuilder RandomAugLowerFemaleSprite() => Sprite(SpriteDict.GetRandomAugLowerFemaleSpriteName());
        public StoreClientBuilder RandomAugUpperSprite() => Sprite(SpriteDict.GetRandomAugUpperSpriteName());
        public StoreClientBuilder RandomAugUpperMaleSprite() => Sprite(SpriteDict.GetRandomAugUpperMaleSpriteName());
        public StoreClientBuilder RandomAugUpperFemaleSprite() => Sprite(SpriteDict.GetRandomAugUpperFemaleSpriteName());
        public StoreClientBuilder RandomAugShadySprite() => Sprite(SpriteDict.GetRandomAugBMSpriteName());
        public StoreClientBuilder RandomAugShadyMaleSprite() => Sprite(SpriteDict.GetRandomAugBMMaleSpriteName());
        public StoreClientBuilder RandomAugShadyFemaleSprite() => Sprite(SpriteDict.GetRandomAugBMFemaleSpriteName());
        public StoreClientBuilder RandomAugSprite() => Sprite(SpriteDict.GetRandomAugSpriteName());
        public StoreClientBuilder LoanSharkSprite() => Sprite(SpriteDict.GetLoanSharkSpriteName());
        #endregion

        public StoreClientBuilder Cooldown(int days)
        {
            _client.cooldown = days;
            return this;
        }

        public StoreClientBuilder Intent(StoreClient.ClientIntent intent)
        {
            _client.clientIntent = intent;
            return this;
        }
        public StoreClientBuilder IntentDialogue() => Intent(StoreClient.ClientIntent.DIALOGUE);
        public StoreClientBuilder IntentBarter() => Intent(StoreClient.ClientIntent.BARTER);
        public StoreClientBuilder IntentAppraisalService() => Intent(StoreClient.ClientIntent.APPRAISAL_SERVICE);
        public StoreClientBuilder IntentBuy() => Intent(StoreClient.ClientIntent.BUY);
        public StoreClientBuilder IntentSell() => Intent(StoreClient.ClientIntent.SELL);
        public StoreClientBuilder IntentInspection() => Intent(StoreClient.ClientIntent.INSPECTION);


        public StoreClientBuilder WholesaleDiscount(int percentage)
        {
            _client.SetWholesale(percentage);
            return this;
        }

        public StoreClientBuilder WithMainDialogue(Action<DialogueBuilder> build)
        {
            if (build == null)
            {
                throw new ArgumentNullException(nameof(build));
            }
            var builder = new DialogueBuilder(_client.mainDialogue, _client.displayName);
            build(builder);
            return this;
        }

        public StoreClient Build()
        {
            if (_addBasicDialog)
            {
                _client.AddBasicDialog();
            }
            // if (_completeClientCreation)
            // {
            //     _client.CompleteClientCreation(_ignoreExposeFunc);
            // }
            return _client;
        }
    }
}

