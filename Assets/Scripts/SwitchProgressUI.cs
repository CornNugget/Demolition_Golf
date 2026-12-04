using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SwitchProgressUI : MonoBehaviour
{
    [SerializeField] private RectTransform dotsContainer;
    [SerializeField] private Image dotTemplate;
    [SerializeField] private TMP_Text switchCountText;

    [SerializeField] private Color inactiveColor = new Color32(105, 105, 105, 255);
    [SerializeField] private Color activeColor = new Color32(155, 224, 74, 255);
    [SerializeField] private float dotSpacing = 28.8f;

    private SwitchActivator3D[] switches = Array.Empty<SwitchActivator3D>();
    private readonly List<Image> dots = new List<Image>();
    private bool initialized;

    private void Start()
    {
        switches = GetLevelSwitches();
        SubscribeToSwitches();

        BuildDots();
        RefreshUI();
        initialized = true;
    }

    private void OnEnable()
    {
        if (initialized == true)
        {
            RefreshUI();
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromSwitches();
    }

    private SwitchActivator3D[] GetLevelSwitches()
    {
        SwitchManager3D switchManager = SwitchManager3D.FindLevelManager();

        if (switchManager != null && switchManager.Switches != null)
        {
            List<SwitchActivator3D> configuredSwitches = new List<SwitchActivator3D>();

            for (int i = 0; i < switchManager.Switches.Length; i++)
            {
                if (switchManager.Switches[i] != null)
                    configuredSwitches.Add(switchManager.Switches[i]);
            }

            return configuredSwitches.ToArray();
        }

        SwitchActivator3D[] discoveredSwitches =
            FindObjectsByType<SwitchActivator3D>(FindObjectsSortMode.None);

        Array.Sort(discoveredSwitches, (left, right) =>
            string.CompareOrdinal(left.gameObject.name, right.gameObject.name));

        return discoveredSwitches;
    }

    private void SubscribeToSwitches()
    {
        for (int i = 0; i < switches.Length; i++)
        {
            if (switches[i] != null)
            {
                switches[i].Activated += RefreshUI;
            }
        }
    }

    private void UnsubscribeFromSwitches()
    {
        for (int i = 0; i < switches.Length; i++)
        {
            if (switches[i] != null)
            {
                switches[i].Activated -= RefreshUI;
            }
        }
    }

    private void BuildDots()
    {
        if (dotsContainer == null || dotTemplate == null)
            return;

        dots.Clear();

        for (int i = 0; i < dotsContainer.childCount; i++)
        {
            Image dot = dotsContainer.GetChild(i).GetComponent<Image>();

            if (dot != null)
                dots.Add(dot);
        }

        while (dots.Count < switches.Length)
        {
            Image dot = Instantiate(dotTemplate, dotsContainer);
            dot.gameObject.name = "Circle (" + dots.Count + ")";
            dots.Add(dot);
        }

        float firstX = -0.5f * (switches.Length - 1) * dotSpacing;

        for (int i = 0; i < dots.Count; i++)
        {
            bool shouldShow = i < switches.Length;
            dots[i].gameObject.SetActive(shouldShow);

            if (shouldShow)
                dots[i].rectTransform.anchoredPosition = new Vector2(firstX + i * dotSpacing, 0f);
        }

        Vector2 containerSize = dotsContainer.sizeDelta;
        containerSize.x = switches.Length == 0
            ? 0f
            : dotTemplate.rectTransform.sizeDelta.x + (switches.Length - 1) * dotSpacing;
        dotsContainer.sizeDelta = containerSize;
    }

    private void RefreshUI()
    {
        int activatedCount = 0;

        for (int i = 0; i < switches.Length; i++)
        {
            bool activated = switches[i] != null && switches[i].IsActivated;

            if (activated)
                activatedCount++;

            if (i < dots.Count)
                dots[i].color = activated ? activeColor : inactiveColor;
        }

        if (switchCountText != null)
            switchCountText.text = activatedCount + " / " + switches.Length;

    }
}
