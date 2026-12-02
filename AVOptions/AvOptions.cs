using System.Runtime.CompilerServices;
using AVOptions.Configurations;
using BepInEx;

namespace AVOptions
{
    [BepInPlugin("com.thejpaproject.AVFX_Options", "Bobot's AV Effect Options", "3.1.0")]
    [BepInDependency("___riskofthunder.RoR2BepInExPack")]
    [BepInDependency("com.rune580.riskofoptions", BepInDependency.DependencyFlags.SoftDependency)]
    public sealed class AvOptions : BaseUnityPlugin
    {
        public static AvOptions Instance;
        
        //sticky bomb, molten perf, wisp, gas, spleen

        [MethodImpl(768)]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification = "RoR2 Mod Lifecycle Method")]
        void Awake()
        {
            Instance = this;

            try
            {
                RiskOfOptions.Configure();


                #region RoR2
                
                new BrilliantBehemothConfiguration(Config);
                    
                new BlastShowerConfiguration(Config);
                new BortalConfiguration(Config);
                PrefabConfigurer.BindVfx("KillEliteFrenzy/NoCooldownEffect", "Brainstalks", $"Enables Brainstalks' screen effect. {Effective.NextActivation}");

                new FireworkTailConfiguration(Config);
                new FrelicAvConfiguration(Config);

                PrefabConfigurer.BindVfx("IgniteOnKill/IgniteExplosionVFX", "Gasoline", $"Enables Gasoline's explosion{Effective.Immediately}");

                new GortalConfiguration(Config);

                new IdpVisualConfiguration(Config);

                new KjaroVisualConfiguration(Config);
                new RunaldsVisualConfiguration(Config);
                
                new RoseBucklerConfiguration(Config);
                new LittleDiscipleConfiguration(Config);
                
                new BarrierConfiguration(Config);
                new ShieldConfiguration(Config);
                
                
                PrefabConfigurer.BindVfx("FireballsOnHit/FireMeatBallGhost", "Molten Perforator Fireballs", $"Enables the Molten Perforator fireballs.{Effective.Immediately}");

                PrefabConfigurer.BindVfx("BleedOnHitAndExplode/BleedOnHitAndExplode_Explosion", $"Shatterspleen", $"Enables Shatterspleen's explosion.{Effective.Immediately}");
                PrefabConfigurer.BindVfx("Tonic/TonicBuffEffect", "Spinel Tonic", $"Enables Spinel Tonic's screen effect. {Effective.NextActivation}");
                PrefabConfigurer.BindVfx("StickyBomb/StickyBombGhost", "Sticky Bomb Bombs", $"Enables Sticky Bomb's bombs.{Effective.Immediately}");
                PrefabConfigurer.BindVfx("StickyBomb/BehemothVFX", "Sticky Bomb Explosion", $"Enables Sticky Bomb's explosion.{Effective.Immediately}");
                
                PrefabConfigurer.BindVfx("ExplodeOnDeath/WilloWispExplosion", "Will-o-the-Wisp", $"Enables Will o' the Wisp's explosion.{Effective.Immediately}");
                
                #endregion

                
                #region SOTV

                new PlasmaShrimpConfiguration(Config);
                PrefabConfigurer.BindVoidVfx("MissileVoid/MissileVoidOrbEffect", "Plasma Shrimp Orbs", $"It's the missiles that shoot out.{Effective.Immediately}");
                
                new ShurikenConfiguration(Config);
                
                new WungusVisualConfiguration(Config);
                new WungusAudioConfiguration(Config);

                new OpalConfiguration(Config);
                new SaferSpacesConfiguration(Config);
                
                #endregion

                #region SOTS
                
                new AntlerConfiguration(Config);
                
                #endregion
                
                #region AC
                
                new FaradaySpurConfiguration(Config);
                new FaradaySpurSoundConfiguration(Config);
                new EclipseLiteConfiguration(Config);
                
                #endregion
                
                #region HC
                
                new GhostBladeConfiguration(Config);
                new TheWakeConfiguration(Config);
                new MajorCatastropheConfiguration(Config);
                
                #endregion

                
                new FlickerConfiguration(Config);
                new DamageFlashConfiguration(Config);


                PrefabConfigurer.BindAsset(Category.UNIT_EFFECTS, "Base/Titan/TitanDeathEffect", "Titan Death", $"Enables Stone Titan's on-death explosion. Disabling will cause Stone Titans to disappear on death instead of creating a corpse.");

                PrefabConfigurer.BindAsset(Category.UNIT_EFFECTS, "Base/Vagrant/VagrantDeathExplosion", "Wandering Vagrant Death", $"Enables Wandering Vagrant's on-death explosion. Disabling will cause Wandering Vagrants to disappear on death instead of creating a corpse.");

                new ViendAudioConfiguration(Config);
                
                new BombardmentDroneConfiguration(Config);
                
                new MiscConfiguration(Config);

            }
            catch (ConfigurationException e)
            {
                Logger.LogError(e);
                Logger.LogError($"Failed to register configuration for {e.Message}\r{e.StackTrace}");
            }

            Logger.LogInfo("Finished!");

        }

    }
}