using BepInEx.Configuration;
using RoR2;
using System;
using System.Linq;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.Utils;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace AVOptions.Configurations
{
    public class WungusVisualConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.SOTV_VFX, Effective.Immediately, "Weeping Fungus Visuals", Description)
    {
        TemporaryVisualEffect _mushroomVoidVisual;
        const string Description =
            """
            Enables Weeping Fungus' visual particle effects. 
            This includes the floating plus symbols, the floating spore particles, and the void star particle effects. 
            Does not affect the generic green healing pulsing effect, that can be configured in .
            """;

        protected override void HandleEvent(object x, EventArgs args) { }

        protected override void SetBehavior()
        {
            IL.RoR2.CharacterBody.UpdateAllTemporaryVisualEffects += CharacterBodyOnUpdateAllTemporaryVisualEffects;
        }

        void CharacterBodyOnUpdateAllTemporaryVisualEffects(ILContext il)
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
            
            
            var method = typeof(CharacterBody).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic).FirstOrDefault(x => x.Name == nameof(CharacterBody.UpdateSingleTemporaryVisualEffect) &&
                x.GetParameters()[1].ParameterType == typeof(GameObject));

            if (method == null)
            {
                Debug.LogError("Couldnt find CharacterBody.UpdateSingleTemporaryVisualEffect!");
                return;
            }

            
            if (!c.TryGotoNext(MoveType.After, x => x.MatchLdsfld(typeof(CharacterBody.AssetReferences), nameof(CharacterBody.AssetReferences.mushroomVoidTempEffectPrefab))) ||
                !c.TryGotoPrev(MoveType.After, x => x.MatchCallOrCallvirt(method)))
            {
                Debug.LogError("WungusVisualConfiguration.CharacterBodyOnUpdateAllTemporaryVisualEffects UpdateSingleTemporaryVisualEffect TryGotoPrev failed");
                return;
            }
            
            c.EmitDelegate(() => _configEntry.Value);
            c.Emit(OpCodes.Brfalse, label);
            
            if (!c.TryGotoNext(MoveType.After, x => x.MatchCallOrCallvirt(method)))
            {
                Debug.LogError("WungusVisualConfiguration.CharacterBodyOnUpdateAllTemporaryVisualEffects UpdateSingleTemporaryVisualEffect TryGotoNext failed");
                return;
            }

            c.MarkLabel(label);
        }
    }
    
    public class WungusAudioConfiguration(ConfigFile configFile) : AvConfiguration(configFile, Category.SOTV_SFX, Effective.Custom, "Weeping Fungus Sound", Description)
    {
        LoopSoundPlayer MushroomVoidAudio;

        const string Description =
            """
            Enables Weeping Fungus sound effects. 

            Disable: Effective immediately
            Enable: Effective on next level
            """;

        protected override void HandleEvent(object x, EventArgs args) => MushroomVoidAudio.enabled = ((ConfigEntry<bool>)x).Value;

        protected override void SetBehavior()
        {
            var mushroomVoidEffectPrefab = Addressables.LoadAssetAsync<GameObject>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC1_MushroomVoid.MushroomVoidEffect_prefab).WaitForCompletion();
            MushroomVoidAudio = mushroomVoidEffectPrefab.GetComponent<LoopSoundPlayer>();
            MushroomVoidAudio.enabled = _configEntry.Value;
        }
    }
}
