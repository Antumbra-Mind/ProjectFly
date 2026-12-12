using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using System.Threading;

namespace CutScene_1
{
    public class CutsceneHangar : MonoBehaviour
    {
        public enum CinematicPhase
        {
            Idle,
            Blackout,
            FadingInToHangar,
            OpeningGatesWithGlare,
            DimmingHangarAndSunFlood,
            ScreenFlashTransition,
            Completed
        }

        [Header("Connected modules")]
        [SerializeField] private HangarDoorsAnimations doorsAnimations;
        [SerializeField] private AircraftLocationAnchor aircraftAnchors;

        [Header("Cameras")]
        [SerializeField] private Camera mainCamera;

        [Header("Inner Lights Settings")]
        [SerializeField] private Light[] hangarInteriorLights;
        [SerializeField] private float initialHangarLightIntensity = 18f;
        [SerializeField] private float dimmedHangarLightIntensity = 4f;
        [SerializeField] private Renderer[] hangarLightMeshes;
        [SerializeField] private Color activeMeshEmissionColor = new Color(1f, 0.9f, 0.75f) * 4f;

        [Header("Sun Glare settings")]
        [SerializeField] private Light sunGlareSpotLight;
        [SerializeField] private Renderer sunShaftMeshRenderer;
        [SerializeField] private float peakSunGlareIntensity = 80f;
        [SerializeField] private float finalHangarSunIntensity = 45f;

        [Header("Global Volume settings")]
        [SerializeField] private Volume globalVolume;
        [SerializeField] private Image screenFadeImage;                    
        [SerializeField] private float sunBlindExposure = 2.6f;
        [SerializeField] private float sunBlindBloom = 3.2f;
        [SerializeField] private float initialBlurFocalLength = 90f;
        [SerializeField] private float normalFocalLength = 35f;

        // Public properties
        public CinematicPhase CurrentState { get; private set; } = CinematicPhase.Idle; 
        public float DoorProgress => doorsAnimations != null ? doorsAnimations.OpenProgress : 0f;

        // Private fields for default values
        private ColorAdjustments _colorAdjustments;
        private Bloom _bloom;
        private DepthOfField _depthOfField;
        private float _defaultExposure;
        private float _defaultBloom;
        private Material _sunShaftMat;
        private Color _sunShaftBaseColor;
        private MaterialPropertyBlock _meshPropBlock;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_Albedo");

        public void Awake()
        {
            _meshPropBlock = new MaterialPropertyBlock();

            if (globalVolume != null && globalVolume.profile != null)
            {
                globalVolume.profile.TryGet(out _colorAdjustments);
                globalVolume.profile.TryGet(out _bloom);
                globalVolume.profile.TryGet(out _depthOfField);

                if (_colorAdjustments != null) _defaultExposure = _colorAdjustments.postExposure.value;
                if (_bloom != null) _defaultBloom = _bloom.intensity.value;
            }

            if (sunShaftMeshRenderer != null)
            {
                _sunShaftMat = sunShaftMeshRenderer.material;
                if (_sunShaftMat.HasProperty(BaseColorId))
                    _sunShaftBaseColor = _sunShaftMat.GetColor(BaseColorId);
            }
        }

        public void SetBlackoutState()
        {
            CurrentState = CinematicPhase.Blackout;

            if(aircraftAnchors != null)
            {
                aircraftAnchors.TeleportToAnchor(AircraftLocationAnchor.AnchorId.Hangar);
            }
            if(doorsAnimations != null)
            {
                doorsAnimations.SetClosedInstantly();
            }

            SetFadeOverlayColor(Color.black, 1f);


        }

        public void PlayFullVisualScene()
        {

        }

        public void StartCutscene()
        {

        }

        public void EndCutscene()
        {
        }

        public void StartHangarDoorAnim()
        {

        }



        // Internal helper methods for visual effects
        private void UpdateSunRaysAndGlare(float progress)
        {
            float glareFactor = 0f;

            if (progress > 0.03f && progress < 0.25f)
            {
                glareFactor = Mathf.InverseLerp(0.03f, 0.25f, progress);
            }
            else if (progress >= 0.25f && progress < 0.5f)
            {
                glareFactor = 1f - Mathf.InverseLerp(0.5f, 0.25f, progress);
            }

            if(sunGlareSpotLight != null)
            {
                float baseSunLevel = Mathf.Lerp(0f, peakSunGlareIntensity * 0.5f, Mathf.Clamp01(progress / 0.5f));
                sunGlareSpotLight.intensity = Mathf.Max(baseSunLevel, peakSunGlareIntensity * glareFactor);
            }

            SetSunShaftAlpha(glareFactor * 0.7f);

            if(_colorAdjustments != null)
            {
                _colorAdjustments.postExposure.value = Mathf.Lerp(_defaultExposure, sunBlindExposure, glareFactor);
            }

            if (_bloom != null)
            {
                _bloom.intensity.value = Mathf.Lerp(_defaultBloom, sunBlindBloom, glareFactor);
            }

        }

        private void SetHangarLights(bool enableState, float intensity)
        {
            if (hangarInteriorLights != null)
            {
                foreach (var light in hangarInteriorLights)
                {
                    if (light != null)
                    {
                        light.enabled = enableState;
                        light.intensity = intensity;
                    }
                }
            }
        }

        private void SetLightMeshesEmission(Color emissionColor)
        { 
            if(hangarLightMeshes == null) return;
            
            foreach (var mesh in hangarLightMeshes)
            {
                if (mesh != null)
                {
                    mesh.GetPropertyBlock(_meshPropBlock);
                    _meshPropBlock.SetColor(EmissionColorId, emissionColor);
                    mesh.SetPropertyBlock(_meshPropBlock);
                }
            }
        }

        private void SetLightsActive(Light[] lights, bool state)
        {
            if(lights == null) return;
            foreach (var light in lights)
            {
                if (light != null)
                {
                    light.enabled = state;
                }
            }
        }

        private void SetSunShaftAlpha(float alpha)
        {
            if (sunShaftMeshRenderer == null || _sunShaftMat == null) return;
            sunShaftMeshRenderer.enabled = alpha > 0.005f;

            if(_sunShaftMat.HasProperty(BaseColorId))
            {
                Color color = _sunShaftBaseColor;
                color.a = alpha;
                _sunShaftMat.SetColor(BaseColorId, color);
            }
        }

        private void SetFadeOverlayColor(Color rgb, float alpha)
        {
            if (screenFadeImage != null)
            {
                screenFadeImage.gameObject.SetActive(alpha > 0.001f);
                screenFadeImage.color = new Color(rgb.r, rgb.g, rgb.b, Mathf.Clamp01(alpha));
            }
        }

        private async Task LerpFadeColorAsync(Color from, Color to, float duration, CancellationToken cancellationToken)
        {
            if (screenFadeImage == null || duration <= 0f)
            {
                SetFadeOverlayColor(to, to.a);
                return;
            }
            screenFadeImage.gameObject.SetActive(true);
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (cancellationToken.IsCancellationRequested) return;
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                screenFadeImage.color = Color.Lerp(from, to, t);
                await Task.Yield();
            }
            SetFadeOverlayColor(to, to.a);
        }

        private async Task DelaySecondsAsync(float seconds, CancellationToken cancellationToken)
        {
            float elapsed = 0f;
            while (elapsed < seconds)
            {
                if (cancellationToken.IsCancellationRequested) return;
                elapsed += Time.deltaTime;
                await Task.Yield();
            }
        }
    }
}

