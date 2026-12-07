using System;
using BepInEx.Configuration;
using BepInEx.Logging;
using RoR2;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using RoR2.ContentManagement;
using RoR2BepInExPack.GameAssetPathsBetter;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace AVOptions.Configurations
{
    public class MiscConfiguration
    {
        static readonly int CutoffScroll = Shader.PropertyToID("_CutoffScroll");
        //private readonly RiskOfOptions _riskOfOptions = RiskOfOptions.Instance;
        private protected ManualLogSource _logger;

        readonly ConfigEntry<int> _shockOverlaySpeed;

        Vector4 origSpeed;

        Material _shockMat;
        Material _shockMatRed;
        
        ParticleSystem _chainEffect;
        ParticleSystem _chainEffectDrone; //Why the fuck this is a separate prefab is beyond me
        ParticleSystem _chainEffectRed;

        internal MiscConfiguration(ConfigFile configFile)
        {
            _logger = BepInEx.Logging.Logger.CreateLogSource($"c.t.a.c.{GetType().Name}");


            _shockOverlaySpeed = configFile.Bind(AvConfiguration.GetCategoryString(Category.FLICKERING), "Shock Effect Speed", 100, "Controls the speed of the electric overlay and overhead effect from the shock and red shock effects.\n\nEffective upon next activation");
            RiskOfOptions.AddSliderOption(_shockOverlaySpeed);

            _logger.LogDebug("Configuration completed.");

            //matIsShockedRed

            
            AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2_DLC3_Drones.matIsShockedRed_mat)).Completed += (x) =>
            {
                _shockMatRed = x.Result;

                origSpeed = _shockMatRed.GetVector(CutoffScroll);
                _shockMatRed.SetVector(CutoffScroll, (_shockOverlaySpeed.Value / 100f) * origSpeed);
            };
            AssetAsyncReferenceManager<GameObject>.LoadAsset(new AssetReferenceT<GameObject>(RoR2_DLC3_Drones.ShockedEffectRed_prefab)).Completed += (x) =>
            {
                _chainEffectRed = x.Result.transform.Find("SphereChainEffect").GetComponent<ParticleSystem>();

                var main = _chainEffectRed.main;
                main.simulationSpeed = (_shockOverlaySpeed.Value / 100f);
            };
            
            AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2_Base_Common.matIsShocked_mat)).Completed += (x) =>
            {
                _shockMat = x.Result;

                _shockMat.SetVector(CutoffScroll, (_shockOverlaySpeed.Value / 100f) * origSpeed);
            };
            AssetAsyncReferenceManager<GameObject>.LoadAsset(new AssetReferenceT<GameObject>(RoR2_Base_Common_VFX.ShockedEffect_prefab)).Completed += (x) =>
            {
                _chainEffect = x.Result.transform.Find("SphereChainEffect").GetComponent<ParticleSystem>();

                var main = _chainEffect.main;
                main.simulationSpeed = (_shockOverlaySpeed.Value / 100f);
            };
            
            AssetAsyncReferenceManager<GameObject>.LoadAsset(new AssetReferenceT<GameObject>(RoR2_DLC3_Drone_Tech.DroneShockedEffect_prefab)).Completed += (x) =>
            {
                _chainEffectDrone = x.Result.transform.Find("SphereChainEffect").GetComponent<ParticleSystem>();

                var main = _chainEffectDrone.main;
                main.simulationSpeed = (_shockOverlaySpeed.Value / 100f);
            };

            _shockOverlaySpeed.SettingChanged += (x, args) =>
            {
                var speed = ((ConfigEntry<int>)x).Value / 100f;
                
                _shockMat.SetVector(CutoffScroll, speed * origSpeed);
                _shockMatRed.SetVector(CutoffScroll, speed * origSpeed);
                
                var main = _chainEffectRed.main;
                main.simulationSpeed = speed;
                
                main = _chainEffect.main;
                main.simulationSpeed = speed;
                
                main = _chainEffectDrone.main;
                main.simulationSpeed = speed;
            };
        }
    }
}
