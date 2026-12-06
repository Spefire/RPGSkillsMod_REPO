using BepInEx.Logging;
using HarmonyLib;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;

[HarmonyPatch(typeof(RunManager), "Update")]
internal static class ClassUI
{
    public static GameObject classUI;
    private static TextMeshProUGUI classText;
    private static TextMeshProUGUI helpIcon;
    private static TextMeshProUGUI helpKey;
    private static TextMeshProUGUI leftArrow;
    private static TextMeshProUGUI rightArrow;
    private static TextMeshProUGUI leftKey;
    private static TextMeshProUGUI rightKey;

    private static void Postfix()
    {
        if (!Plugin.EnableMod.Value)
            return;

        if (LevelGenerator.Instance == null)
            return;

        if (!LevelGenerator.Instance.Generated)
            return;

        if (classUI == null)
            CreateUI();

        Refresh();
        if (HudGuard.IsGameOverlayActive)
        {
            classUI.SetActive(false);
            return;
        }

        bool canChangeClass =
            SemiFunc.RunIsLobby() ||
            SemiFunc.RunIsShop() ||
            (Plugin.DebugAllow && SemiFunc.RunIsLevel());

        if (canChangeClass)
        {
            if (!InputGuard.IsTyping && Input.GetKeyDown(Plugin.PreviousClassKey.Value))
            {
                PreviousClass();
                Refresh();
            }

            if (!InputGuard.IsTyping && Input.GetKeyDown(Plugin.NextClassKey.Value))
            {
                NextClass();
                Refresh();
            }
        }

        bool showHelp = Plugin.SelectedClass != PlayerClass.None;

        if (canChangeClass)
        {
            classUI.SetActive(true);
            helpIcon.gameObject.SetActive(showHelp);
            helpKey.gameObject.SetActive(showHelp);
            leftArrow.gameObject.SetActive(true);
            rightArrow.gameObject.SetActive(true);
            leftKey.gameObject.SetActive(true);
            rightKey.gameObject.SetActive(true);
        }
        else if (SemiFunc.RunIsLevel())
        {
            classUI.SetActive(true);
            helpIcon.gameObject.SetActive(showHelp);
            helpKey.gameObject.SetActive(showHelp);
            leftArrow.gameObject.SetActive(false);
            rightArrow.gameObject.SetActive(false);
            leftKey.gameObject.SetActive(false);
            rightKey.gameObject.SetActive(false);
        }
        else
        {
            classUI.SetActive(false);
        }
    }

    private static void CreateUI()
    {
        classUI = UnityEngine.Object.Instantiate(
            EnergyUI.instance.gameObject,
            EnergyUI.instance.transform.parent);

        classUI.name = "ClassUI";

        UnityEngine.Object.Destroy(classUI.GetComponent<EnergyUI>());

        DestroyIfExists(classUI.transform, "EnergyMax");
        DestroyIfExists(classUI.transform, "Zap");
        DestroyIfExists(classUI.transform, "Scanlines");

        classText = classUI.GetComponent<TextMeshProUGUI>();
        classText.fontSize = 32;
        classText.color = Color.white;
        classText.alignment = TextAlignmentOptions.MidlineLeft;

        RectTransform rect = classUI.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(260, 30);
        rect.anchoredPosition = new Vector2(0, -62);

        helpIcon = CreateText("HelpIcon", "■", new Vector2(-120, -25), 24, Color.yellow);
        leftArrow = CreateText("LeftArrow", "◀", new Vector2(-90, -25), 24, Color.yellow);
        rightArrow = CreateText("RightArrow", "▶", new Vector2(-60, -25), 24, Color.yellow);

        helpKey = CreateText("HelpKey", Plugin.ToggleSkillUIKey.Value.ToString(), new Vector2(-120, -50), 16, Color.grey);
        leftKey = CreateText("LeftKey", Plugin.PreviousClassKey.Value.ToString(), new Vector2(-90, -50), 16, Color.grey);
        rightKey = CreateText("RightKey", Plugin.NextClassKey.Value.ToString(), new Vector2(-60, -50), 16, Color.grey);

        Refresh();
    }

    private static TextMeshProUGUI CreateText(
        string name,
        string text,
        Vector2 position,
        float size,
        Color color)
    {
        GameObject go = new GameObject(name);

        go.transform.SetParent(classUI.transform, false);

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchoredPosition = position;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();

        tmp.font = classText.font;
        tmp.fontSharedMaterial = classText.fontSharedMaterial;
        tmp.alignment = TextAlignmentOptions.Center;

        tmp.fontSize = size;
        tmp.color = color;
        tmp.text = text;

        return tmp;
    }

    private static void Refresh()
    {
        if (classText == null)
            return;

        classText.text = Loc.Tr(Plugin.SelectedClass == PlayerClass.None
            ? "No class"
            : Plugin.SelectedClass.ToString());
    }

    private static void PreviousClass()
    {
        SkillManager.CancelAll();

        int count = Enum.GetValues(typeof(PlayerClass)).Length;

        Plugin.SelectedClass =
            (PlayerClass)(((int)Plugin.SelectedClass - 1 + count) % count);
    }

    private static void NextClass()
    {
        SkillManager.CancelAll();

        int count = Enum.GetValues(typeof(PlayerClass)).Length;

        Plugin.SelectedClass =
            (PlayerClass)(((int)Plugin.SelectedClass + 1) % count);
    }

    private static void DestroyIfExists(Transform parent, string name)
    {
        Transform t = parent.Find(name);

        if (t != null)
            UnityEngine.Object.Destroy(t.gameObject);
    }
}