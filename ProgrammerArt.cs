using HarmonyLib;
using OWML.Common;
using OWML.ModHelper;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ProgrammerArt
{
    public class ProgrammerArt : ModBehaviour
    {
        public static ProgrammerArt Instance;
        PlayerResources resourcePack;
        bool _hudBuilt;
        public bool HudBuilt => _hudBuilt;
        public int theChosenOne;
        static readonly ToolMode[] SlotTools = {
            ToolMode.None, ToolMode.Probe, ToolMode.SignalScope, ToolMode.Translator, ToolMode.Item,
            ToolMode.None, ToolMode.None, ToolMode.None, ToolMode.None
        };

        public void Awake()
        {
            Instance = this;
            // You won't be able to access OWML's mod helper in Awake.
            // So you probably don't want to do anything here.
            // Use Start() instead.
        }

        public void Start()
        {
            // Starting here, you'll have access to OWML's mod helper.
            ModHelper.Console.WriteLine($"My mod {nameof(ProgrammerArt)} is loaded!", MessageType.Success);

            new Harmony("Stacik.ProgrammerArt").PatchAll(Assembly.GetExecutingAssembly());

            // Example of accessing game code.
            OnCompleteSceneLoad(OWScene.TitleScreen, OWScene.TitleScreen); // We start on title screen
            LoadManager.OnCompleteSceneLoad += OnCompleteSceneLoad;
        }
        void ToggleFlashlight()
        {
            var f = Locator.GetFlashlight();
            if (f == null || PlayerState.InDreamWorld()) return;
            if (f.IsFlashlightOn()) f.TurnOff(); else f.TurnOn();
        }

        public void Update()
        {
            if (!_hudBuilt) return;
            if (resourcePack == null) resourcePack = FindObjectOfType<PlayerResources>();
            if (resourcePack == null) return;

            int pts = resourcePack.GetHealth() <= 0 ? 0 : Mathf.Max(1, Mathf.CeilToInt(resourcePack.GetHealthFraction() * 20f)); // math is scary
            for (int i = 0; i < 10; i++)
            {
                HotbarHud.Full[i].enabled = pts >= (i + 1) * 2;
                HotbarHud.Half[i].enabled = pts == i * 2 + 1;
            }
            if (OWInput.IsInputMode(InputMode.Character))
            {
                int prev = theChosenOne;
                var kb = Keyboard.current;
                var mouse = Mouse.current;

                if (kb != null)
                    for (int i = 0; i < 9; i++)
                        if (kb[Key.Digit1 + i].wasPressedThisFrame) theChosenOne = i;

                bool key5 = kb != null && kb[Key.Digit5].wasPressedThisFrame;

                if (mouse != null)
                {
                    float scroll = mouse.scroll.ReadValue().y;
                    if (scroll != 0) theChosenOne = ((theChosenOne - (int)Mathf.Sign(scroll)) % 9 + 9) % 9;
                }
                if (theChosenOne == 4 && (theChosenOne != prev || key5)) ToggleFlashlight();
                else if (theChosenOne != prev) EquipSlot(theChosenOne);
                HotbarHud.Select(theChosenOne);
            }

            bool suit = PlayerState.IsWearingSuit();
            for (int i = 0; i < 10; i++)
            {
                HotbarHud.Armor[i].enabled = suit;
            }
            var fl = Locator.GetFlashlight();
            bool flOn = fl != null && fl.IsFlashlightOn();
            for (int i = 0; i < HotbarHud.Icons.Length; i++)
            {
                var icon = HotbarHud.Icons[i];
                if (icon == null) continue;
                icon.enabled = (i == 4) || suit; // flashlight is always there for you
                if (i == 4) icon.color = flOn ? Color.white : new Color(1, 1, 1, 0.4f);
            }

            if (resourcePack != null)
            {
                HotbarHud.Fuel.fillAmount = resourcePack.GetFuelFraction();

                int n = Mathf.CeilToInt(resourcePack.GetOxygenFraction() * 10f); // full bubbles
                for (int i = 0; i < 10; i++)
                    HotbarHud.Bubbles[i].enabled = suit && i < n;
            }
        }
        void EquipSlot(int slot)
        {
            var swapper = Locator.GetToolModeSwapper();
            if (swapper == null || !PlayerState.IsWearingSuit()) return; // tools need the suit

            var mode = SlotTools[slot];
            if (mode == ToolMode.None) swapper.UnequipTool();
            else swapper.EquipToolMode(mode);
        }

        public void OnCompleteSceneLoad(OWScene previousScene, OWScene newScene)
        {
            _hudBuilt = false;
            resourcePack = null;
            if (newScene != OWScene.SolarSystem) return; // EOTU is scary
            ModHelper.Console.WriteLine("Loaded into solar system!", MessageType.Success);
            HotbarHud.Build(ModHelper.Manifest.ModFolderPath); // headaches in another file
            _hudBuilt = true;
        }
        [HarmonyPatch(typeof(ReticleController), "LateUpdate")]
        public static class ReticlePatch
        {
            static void Postfix(Image ____image, Canvas ____canvas)
            {
                if (HotbarHud.Crosshair == null) return;    

                HotbarHud.Crosshair.enabled = ____canvas.enabled && ____image.enabled;
                ____image.enabled = false; // hide OW's crosshair
            }
        }

        [HarmonyPatch(typeof(ToolModeSwapper), "GetAutoEquipTranslator")]
        public static class AutoEquipPatch
        {
            static void Postfix(ref bool __result)
            {
                if (ProgrammerArt.Instance.theChosenOne == 3) // 4th slot
                    __result = false;
            }
        }
        [HarmonyPatch(typeof(Flashlight), "Update")]
        public static class NoFlashlightKey
        {
            static bool Prefix() => !ProgrammerArt.Instance.HudBuilt;
        }
        [HarmonyPatch(typeof(HUDCanvas), "Update")]
        public static class HideGauges
        {
            static void Postfix(Transform ____gaugeGroupTransform)
            {
                if (____gaugeGroupTransform == null) return;
                bool hide = ProgrammerArt.Instance.HudBuilt;
                if (____gaugeGroupTransform.gameObject.activeSelf == hide)
                    ____gaugeGroupTransform.gameObject.SetActive(!hide);
            }
        }
    }

}
