using UnityEngine;
using UnityEngine.UI;

public class CompassUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private CanvasGroup compassGroup;
    [SerializeField] private RectTransform arrow;
    [SerializeField] private float turnSpeed = 12f;

    [Header("Tutorial Switch Feedback")]
    [SerializeField] private float pulseDuration = 1.2f;
    [SerializeField] private float pulseScale = 1.25f;
    [SerializeField] private float pulseFrequency = 3f;
    [SerializeField] private Color glowColor = new Color(0.55f, 0.94f, 0.25f, 0.9f);

    private Transform player;
    private Camera playerCamera;
    private GoalTrigger goal;
    private SwitchManager3D switchManager;
    private SwitchManager3D[] sectionSwitchManagers;
    private TutorialUI tutorialUI;
    private TutorialSectionTrigger[] tutorialTriggers;
    private Tutorial2SectionTrigger[] tutorial2Triggers;
    private SwitchActivator3D[] tutorialSwitches;
    private Graphic[] arrowGraphics;
    private Color[] arrowBaseColors;
    private Outline[] arrowGlow;
    private Vector3 arrowBaseScale;
    private float pulseTimeRemaining;
    private bool tutorialSectionComplete;
    private int tutorial2Section = 1;

    private void Start()
    {
        FindLevelReferences();
        EnsureStandardSwitchBarVisible();
        PrepareTutorialFeedback();
        SubscribeToLevelEvents();
        SetVisible(false);
    }

    private void OnDestroy()
    {
        UnsubscribeFromLevelEvents();
    }

    private void Update()
    {
        if (player == null || playerCamera == null)
        {
            FindPlayerReferences();
        }

        Transform target = GetCurrentTarget();
        bool shouldShow = player != null && playerCamera != null && target != null;
        SetVisible(shouldShow);
        UpdateTutorialFeedback();

        if (shouldShow == false)
        {
            return;
        }

        Vector3 direction = target.position - player.position;
        direction.y = 0f;

        Vector3 cameraForward = playerCamera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        if (direction.sqrMagnitude < 0.01f || cameraForward.sqrMagnitude < 0.01f)
        {
            return;
        }

        direction.Normalize();
        Vector3 cameraRight = Vector3.Cross(Vector3.up, cameraForward);
        float angle = Mathf.Atan2(
            Vector3.Dot(direction, cameraRight),
            Vector3.Dot(direction, cameraForward)) * Mathf.Rad2Deg;

        float z = Mathf.LerpAngle(
            arrow.localEulerAngles.z,
            -angle,
            turnSpeed * Time.unscaledDeltaTime);

        arrow.localRotation = Quaternion.Euler(0f, 0f, z);
    }

    private void FindLevelReferences()
    {
        FindPlayerReferences();
        goal = FindFirstObjectByType<GoalTrigger>();
        switchManager = SwitchManager3D.FindLevelManager();
        sectionSwitchManagers =
            FindObjectsByType<SwitchManager3D>(FindObjectsSortMode.None);
        tutorialUI = FindFirstObjectByType<TutorialUI>();
        tutorialTriggers = FindObjectsByType<TutorialSectionTrigger>(FindObjectsSortMode.None);
        tutorial2Triggers =
            FindObjectsByType<Tutorial2SectionTrigger>(FindObjectsSortMode.None);
        tutorialSwitches =
            FindObjectsByType<SwitchActivator3D>(FindObjectsSortMode.None);
    }

    private void EnsureStandardSwitchBarVisible()
    {
        Tutorial2SectionTrigger tutorial2Section =
            FindFirstObjectByType<Tutorial2SectionTrigger>();

        if (tutorialUI != null || tutorial2Section != null)
        {
            return;
        }

        SwitchProgressUI switchBar =
            FindFirstObjectByType<SwitchProgressUI>(FindObjectsInactive.Include);

        if (switchBar != null)
        {
            switchBar.gameObject.SetActive(true);
        }
    }

    private void PrepareTutorialFeedback()
    {
        arrowBaseScale = arrow.localScale;

        arrowGraphics = arrow.GetComponentsInChildren<Graphic>();
        arrowBaseColors = new Color[arrowGraphics.Length];
        arrowGlow = new Outline[arrowGraphics.Length];

        for (int i = 0; i < arrowGraphics.Length; i++)
        {
            arrowBaseColors[i] = arrowGraphics[i].color;
            Outline outline = arrowGraphics[i].GetComponent<Outline>();

            if (outline == null)
            {
                outline = arrowGraphics[i].gameObject.AddComponent<Outline>();
            }

            outline.effectDistance = new Vector2(4f, -4f);
            outline.useGraphicAlpha = true;
            outline.enabled = false;
            arrowGlow[i] = outline;
        }

    }

    private void SubscribeToLevelEvents()
    {
        for (int i = 0; i < sectionSwitchManagers.Length; i++)
        {
            if (sectionSwitchManagers[i] != null)
            {
                sectionSwitchManagers[i].GoalUnlocked += HandleGoalUnlocked;
            }
        }

        for (int i = 0; i < tutorialSwitches.Length; i++)
        {
            if (tutorialSwitches[i] != null)
            {
                tutorialSwitches[i].Activated += HandleSwitchActivated;
            }
        }

        if (tutorialUI != null)
        {
            tutorialUI.SectionChanged += HandleTutorialSectionChanged;
        }

        for (int i = 0; i < tutorial2Triggers.Length; i++)
        {
            tutorial2Triggers[i].PlayerEntered += HandleTutorial2SectionEntered;
        }

    }

    private void UnsubscribeFromLevelEvents()
    {
        for (int i = 0; i < sectionSwitchManagers.Length; i++)
        {
            if (sectionSwitchManagers[i] != null)
            {
                sectionSwitchManagers[i].GoalUnlocked -= HandleGoalUnlocked;
            }
        }

        for (int i = 0; i < tutorialSwitches.Length; i++)
        {
            if (tutorialSwitches[i] != null)
            {
                tutorialSwitches[i].Activated -= HandleSwitchActivated;
            }
        }

        if (tutorialUI != null)
        {
            tutorialUI.SectionChanged -= HandleTutorialSectionChanged;
        }

        for (int i = 0; i < tutorial2Triggers.Length; i++)
        {
            if (tutorial2Triggers[i] != null)
            {
                tutorial2Triggers[i].PlayerEntered -= HandleTutorial2SectionEntered;
            }
        }

    }

    private void HandleSwitchActivated()
    {
        if (tutorialUI != null)
        {
            pulseTimeRemaining = pulseDuration;
        }
    }

    private void HandleGoalUnlocked()
    {
        if (IsTutorial() == true)
        {
            tutorialSectionComplete = true;
            pulseTimeRemaining = pulseDuration;
        }
    }

    private void HandleTutorialSectionChanged(int sectionNumber)
    {
        tutorialSectionComplete = false;
        pulseTimeRemaining = 0f;
        arrow.localScale = arrowBaseScale;
        SetGlow(false, 0f);
    }

    private void HandleTutorial2SectionEntered(int sectionNumber)
    {
        tutorial2Section = sectionNumber;
        HandleTutorialSectionChanged(sectionNumber);
    }

    private bool IsTutorial()
    {
        return tutorialUI != null || tutorial2Triggers.Length > 0;
    }

    private void UpdateTutorialFeedback()
    {
        if (pulseTimeRemaining <= 0f)
        {
            arrow.localScale = arrowBaseScale;
            bool objectiveComplete;

            if (IsTutorial() == true)
            {
                objectiveComplete = tutorialSectionComplete;
            }
            else
            {
                objectiveComplete =
                    switchManager != null && switchManager.IsGoalUnlocked;
            }

            SetGlow(objectiveComplete, objectiveComplete ? glowColor.a : 0f);
            return;
        }

        pulseTimeRemaining -= Time.unscaledDeltaTime;

        float elapsed = pulseDuration - pulseTimeRemaining;
        float strength = Mathf.Clamp01(pulseTimeRemaining / pulseDuration);
        float wave = (Mathf.Sin(elapsed * pulseFrequency * Mathf.PI * 2f) + 1f) * 0.5f;
        float scale = 1f + ((pulseScale - 1f) * wave * strength);

        arrow.localScale = arrowBaseScale * scale;
        SetGlow(true, glowColor.a * strength);
    }

    private void SetGlow(bool enabled, float alpha)
    {
        Color color = glowColor;
        color.a = alpha;

        for (int i = 0; i < arrowGlow.Length; i++)
        {
            Color arrowColor = enabled ? glowColor : arrowBaseColors[i];
            arrowColor.a = arrowBaseColors[i].a;
            arrowGraphics[i].color = arrowColor;
            arrowGlow[i].effectColor = color;
            arrowGlow[i].enabled = enabled;
        }
    }

    private void FindPlayerReferences()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject != null ? playerObject.transform : null;
        playerCamera = Camera.main;
    }

    private Transform GetCurrentTarget()
    {
        if (tutorialUI != null && tutorialUI.CurrentSection < 3)
        {
            return FindTutorialTarget(tutorialUI.CurrentSection + 1);
        }

        if (tutorial2Triggers.Length > 0 && tutorial2Section < 3)
        {
            return FindTutorial2Target(tutorial2Section + 1);
        }

        if (goal == null)
        {
            return null;
        }

        if (switchManager != null && switchManager.IsGoalUnlocked == false)
        {
            return null;
        }

        return goal.transform;
    }

    private Transform FindTutorialTarget(int sectionNumber)
    {
        for (int i = 0; i < tutorialTriggers.Length; i++)
        {
            if (tutorialTriggers[i].SectionNumber == sectionNumber)
            {
                return tutorialTriggers[i].transform;
            }
        }

        return null;
    }

    private Transform FindTutorial2Target(int sectionNumber)
    {
        for (int i = 0; i < tutorial2Triggers.Length; i++)
        {
            if (tutorial2Triggers[i].SectionNumber == sectionNumber)
            {
                return tutorial2Triggers[i].transform;
            }
        }

        return null;
    }

    private void SetVisible(bool visible)
    {
        if (compassGroup == null)
        {
            return;
        }

        compassGroup.alpha = visible ? 1f : 0f;
        compassGroup.interactable = false;
        compassGroup.blocksRaycasts = false;
    }
}
