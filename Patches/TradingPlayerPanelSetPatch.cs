using EFT.UI;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace TraderSpace
{
    internal sealed class TradingPlayerPanelSetPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(TradingPlayerPanel).GetMethod(
                nameof(TradingPlayerPanel.Set),
                BindingFlags.Instance | BindingFlags.Public);
        }

        [PatchPostfix]
        private static void Postfix(TradingPlayerPanel __instance)
        {
            Compact(__instance);
        }

        internal static void Compact(TradingPlayerPanel panel)
        {
            HideField(panel, "_level");
            HidePlayerPreview(panel);

            CaptureOriginalPositions(panel);
            ApplyWidth(panel, Settings.PanelWidth.Value);
            ApplyFieldOffset(panel, "_nickname", Settings.NameOffsetX.Value, Settings.NameOffsetY.Value);
            ApplyFieldOffset(panel, "_moneyCountPanel", Settings.MoneyOffsetX.Value, Settings.MoneyOffsetY.Value);
            ApplyFieldOffset(panel, "_levelIcon", Settings.LevelIconOffsetX.Value, Settings.LevelIconOffsetY.Value);
            ApplyRequirements(panel);
            ApplyDividerLine(panel);

            panel.gameObject.SetActive(true);
        }

        private static void ApplyWidth(TradingPlayerPanel panel, float width)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.anchorMin = new Vector2(1f, rectTransform.anchorMin.y);
                rectTransform.anchorMax = new Vector2(1f, rectTransform.anchorMax.y);
                rectTransform.pivot = new Vector2(1f, rectTransform.pivot.y);
                rectTransform.sizeDelta = new Vector2(width, rectTransform.sizeDelta.y);
                rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            }

            LayoutElement layoutElement = panel.GetComponent<LayoutElement>() ?? panel.gameObject.AddComponent<LayoutElement>();
            layoutElement.minWidth = width;
            layoutElement.preferredWidth = width;
            layoutElement.flexibleWidth = 0f;
        }

        private static void CaptureOriginalPositions(TradingPlayerPanel panel)
        {
            PrepareOffsetTarget(GetFieldGameObject(panel, "_nickname"));
            PrepareOffsetTarget(GetFieldGameObject(panel, "_moneyCountPanel"));
            PrepareOffsetTarget(GetFieldGameObject(panel, "_levelIcon"));
            PrepareOffsetTarget(FindChildByName(panel.transform, "Loyalty Level Panel"));
            PrepareOffsetTarget(FindChildByName(panel.transform, "Next Loyalty Level Panel"));
            PrepareOffsetTarget(FindChildByName(panel.transform, "Delimiter"));
        }

        private static void PrepareOffsetTarget(GameObject gameObject)
        {
            RectTransform rectTransform = gameObject != null ? gameObject.GetComponent<RectTransform>() : null;
            if (rectTransform == null || gameObject.GetComponent<OriginalPosition>() != null)
            {
                return;
            }

            Vector3 worldPosition = rectTransform.position;
            rectTransform.anchorMin = new Vector2(1f, rectTransform.anchorMin.y);
            rectTransform.anchorMax = new Vector2(1f, rectTransform.anchorMax.y);
            rectTransform.pivot = new Vector2(1f, rectTransform.pivot.y);
            rectTransform.position = worldPosition;

            EnsureOriginalPosition(gameObject);
        }

        private static void ApplyRequirements(TradingPlayerPanel panel)
        {
            GameObject currentPanel = FindChildByName(panel.transform, "Loyalty Level Panel");
            GameObject nextPanel = FindChildByName(panel.transform, "Next Loyalty Level Panel");
            ApplyOffset(currentPanel, Settings.TraderRequirementsOffsetX.Value, Settings.TraderRequirementsOffsetY.Value);
            ApplyOffset(nextPanel, Settings.TraderRequirementsOffsetX.Value, Settings.TraderRequirementsOffsetY.Value);
        }

        private static void ApplyDividerLine(TradingPlayerPanel panel)
        {
            GameObject line = FindChildByName(panel.transform, "Delimiter");
            if (line != null)
            {
                ApplyOffset(line, Settings.DividerLineOffsetX.Value, Settings.DividerLineOffsetY.Value);
            }
        }

        private static void ApplyFieldOffset(TradingPlayerPanel panel, string fieldName, float offsetX, float offsetY)
        {
            ApplyOffset(GetFieldGameObject(panel, fieldName), offsetX, offsetY);
        }

        private static void ApplyOffset(GameObject gameObject, float offsetX, float offsetY)
        {
            if (gameObject == null)
            {
                return;
            }

            RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
            if (rectTransform == null)
            {
                return;
            }

            OriginalPosition position = EnsureOriginalPosition(gameObject);
            rectTransform.anchoredPosition = position.Value + new Vector2(offsetX, offsetY);
        }

        private static OriginalPosition EnsureOriginalPosition(GameObject gameObject)
        {
            if (gameObject == null)
            {
                return null;
            }

            OriginalPosition position = gameObject.GetComponent<OriginalPosition>();
            if (position == null)
            {
                position = gameObject.AddComponent<OriginalPosition>();
                RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
                position.Value = rectTransform != null ? rectTransform.anchoredPosition : Vector2.zero;
            }

            return position;
        }

        private static void HideField(TradingPlayerPanel panel, string fieldName)
        {
            SetActive(GetFieldGameObject(panel, fieldName), false);
        }

        private static void HidePlayerPreview(TradingPlayerPanel panel)
        {
            GameObject playerAvatar = FindChildByName(panel.transform, "PlayerAvatar");
            SetActive(playerAvatar, false);
        }

        private static GameObject GetFieldGameObject(TradingPlayerPanel panel, string fieldName)
        {
            FieldInfo field = typeof(TradingPlayerPanel).GetField(fieldName, BindingFlags.Instance | BindingFlags.Public| BindingFlags.NonPublic);
            object value = field?.GetValue(panel);

            if (value is GameObject gameObject)
            {
                return gameObject;
            }

            if (value is Component component)
            {
                return component.gameObject;
            }

            return null;
        }

        private static GameObject FindChildByName(Transform root, string name)
        {
            foreach (Transform child in root)
            {
                if (child.name == name)
                {
                    return child.gameObject;
                }

                GameObject nested = FindChildByName(child, name);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }

        private static void SetActive(GameObject gameObject, bool active)
        {
            if (gameObject != null)
            {
                gameObject.SetActive(active);
            }
        }

        private sealed class OriginalPosition : MonoBehaviour
        {
            public Vector2 Value;
        }
    }
}