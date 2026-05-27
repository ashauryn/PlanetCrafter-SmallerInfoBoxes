using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using SpaceCraft;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InfoBoxScaler
{
    [BepInPlugin("ashauryn.theplanetcrafter.infoboxscaler", PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        static ConfigEntry<float> scale;
        static ConfigEntry<bool>  correctPosition;
        static ConfigEntry<float> backgroundOpacity;
        static ConfigEntry<bool>  enableExtraOffset;
        static ConfigEntry<float> extraOffsetX;
        static ConfigEntry<float> extraOffsetY;

        static ManualLogSource logger;

        // The grey panel chrome (direct children of Container) we fade.
        static readonly string[] BackgroundNames = { "BackgroundBlack", "Border" };

        private void Awake()
        {
            logger = Logger;

            scale = Config.Bind("Size", "Scale", 0.5f,
                "Uniform scale for the item info box (the hover description/recipe panel shown in " +
                "inventory, crafting, blueprints, and trading). 1.0 = vanilla. Below 1.0 shrinks it.");

            correctPosition = Config.Bind("Position", "CorrectPosition", true,
                "Keep the box's top-left corner anchored next to the hovered item when scaled. " +
                "Disable to see the raw (uncorrected) placement.");

            backgroundOpacity = Config.Bind("Appearance", "BackgroundOpacity", 0.9f,
                "Opacity of the box's grey background only, 0.0 (transparent) to 1.0 (vanilla). " +
                "Text and ingredient icons are forced fully opaque so they stay readable against " +
                "the translucent panel. Try 0.5-0.9 to see items behind the box.");

            enableExtraOffset = Config.Bind("Position", "EnableExtraOffset", false,
                "Add a further manual offset on top of the automatic correction, for fine-tuning.");
            extraOffsetX = Config.Bind("Position", "ExtraOffsetX", 0f,
                "Extra horizontal offset (local units) applied when EnableExtraOffset is true.");
            extraOffsetY = Config.Bind("Position", "ExtraOffsetY", 0f,
                "Extra vertical offset (local units) applied when EnableExtraOffset is true.");

            logger.LogInfo($"Plugin {PluginInfo.PLUGIN_GUID} {PluginInfo.PLUGIN_VERSION} loaded.");
            var harmony = new Harmony(PluginInfo.PLUGIN_GUID);
            harmony.PatchAll(typeof(Plugin));
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GroupInfosDisplayer), "LateUpdate")]
        static void Patch_GroupInfosDisplayer_LateUpdate(GroupInfosDisplayer __instance)
        {
            if (__instance == null) return;

            var box = __instance.transform.Find("Container") as RectTransform;
            if (box == null)
            {
                logger.LogWarning("Could not find child 'Container'; skipping.");
                return;
            }

            float s = Mathf.Max(0.05f, scale.Value);

            // --- Position correction: keep the top-left corner fixed ---
            if (correctPosition.Value)
            {
                Vector2 size = box.rect.size;
                Vector2 pivot = box.pivot;
                Vector2 pivotToTopLeft = new Vector2((0f - pivot.x) * size.x, (1f - pivot.y) * size.y);
                box.anchoredPosition -= (s - 1f) * pivotToTopLeft;
            }

            // --- Scale ---
            box.localScale = new Vector3(s, s, 1f);

            // --- Background-only translucency ---
            // We fade only the grey panel chrome (BackgroundBlack, Border). We deliberately do
            // NOT touch the ingredient icon 'Image': the game sets its alpha per hover to grey out
            // ingredients the player lacks (alpha ~0.35 / dark color when missing, full when owned),
            // so forcing it opaque would defeat that availability cue. We DO bump the hex frame
            // pieces (Background/BackgroundLines/Fill) toward solid so the hexes read against the
            // translucent panel, scaled by a floor so they never fully vanish.
            float a = Mathf.Clamp01(backgroundOpacity.Value);

            // Panel chrome: multiply design alpha by opacity (restores exactly at a==1.0).
            foreach (var name in BackgroundNames)
            {
                var child = box.Find(name);
                if (child == null) continue;
                var img = child.GetComponent<Image>();
                if (img == null) continue;
                var c = img.color;
                c.a = GetBaseAlpha(name) * a;
                img.color = c;
            }

            // Hex frames: keep them readable against a faded panel by holding their alpha at a
            // floor (no lower than their design alpha) regardless of panel opacity. At a==1.0
            // they sit at exactly their design alpha (full restore). The item icon 'Image' is
            // left untouched so the game's ingredient-greying still shows.
            var grid = box.Find("Grid");
            if (grid != null)
            {
                foreach (Transform gd in grid)        // each GroupDisplayer (ingredient hex)
                {
                    if (!gd.gameObject.activeSelf) continue;
                    RestoreFrameAlpha(gd.Find("Background"),      0.400f);
                    RestoreFrameAlpha(gd.Find("BackgroundLines"), 0.627f);
                    RestoreFrameAlpha(gd.Find("Fill"),            0.518f);
                }
            }

            // --- Optional manual fine-tune offset ---
            if (enableExtraOffset.Value)
                box.anchoredPosition += new Vector2(extraOffsetX.Value, extraOffsetY.Value);
        }

        // Hold a frame graphic at its design alpha (a floor), so it stays readable when the
        // panel behind it is faded. Setting it to exactly the design alpha also means at
        // BackgroundOpacity 1.0 the box is pixel-identical to vanilla.
        static void RestoreFrameAlpha(Transform t, float designAlpha)
        {
            if (t == null) return;
            var img = t.GetComponent<Image>();
            if (img == null) return;
            var c = img.color;
            c.a = designAlpha;
            img.color = c;
        }

        // Vanilla design alphas from the graphic dump, so opacity multiplies rather than discards.
        static float GetBaseAlpha(string name)
        {
            switch (name)
            {
                case "BackgroundBlack": return 1.000f;
                case "Border":          return 0.784f;
                default:                return 1.000f;
            }
        }
    }
}
