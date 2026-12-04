using System;
using UnityEngine;

public class SwitchManager3D : MonoBehaviour
{
    public event Action GoalUnlocked;

    [SerializeField]
    private SwitchActivator3D[] switches;

    [SerializeField]
    private GameObject goalBlocker;

    private bool isGoalUnlocked = false;

    public bool IsGoalUnlocked
    {
        get
        {
            return isGoalUnlocked;
        }
    }

    public SwitchActivator3D[] Switches
    {
        get
        {
            return switches;
        }
    }

    public static SwitchManager3D FindLevelManager()
    {
        SwitchManager3D[] managers =
            FindObjectsByType<SwitchManager3D>(FindObjectsSortMode.None);

        SwitchManager3D selectedManager = null;
        int largestSwitchCount = -1;

        for (int i = 0; i < managers.Length; i++)
        {
            int configuredSwitchCount = 0;

            if (managers[i].Switches != null)
            {
                for (int j = 0; j < managers[i].Switches.Length; j++)
                {
                    if (managers[i].Switches[j] != null)
                    {
                        configuredSwitchCount++;
                    }
                }
            }

            if (configuredSwitchCount > largestSwitchCount)
            {
                selectedManager = managers[i];
                largestSwitchCount = configuredSwitchCount;
            }
        }

        return selectedManager;
    }

    private void Start()
    {
        isGoalUnlocked = false;

        if (goalBlocker != null)
        {
            goalBlocker.SetActive(true);
        }
    }

    private void Update()
    {
        if (isGoalUnlocked == true)
        {
            return;
        }

        CheckAllSwitches();
    }

    private void CheckAllSwitches()
    {
        if (switches == null)
        {
            return;
        }

        if (switches.Length == 0)
        {
            return;
        }

        for (int i = 0; i < switches.Length; i++)
        {
            SwitchActivator3D currentSwitch = switches[i];

            if (currentSwitch == null)
            {
                return;
            }

            if (currentSwitch.IsActivated == false)
            {
                return;
            }
        }

        UnlockGoal();
    }

    private void UnlockGoal()
    {
        isGoalUnlocked = true;

        if (goalBlocker != null)
        {
            goalBlocker.SetActive(false);
        }

        GoalUnlocked?.Invoke();

        Debug.Log("All switches activated. Goal unlocked!", this);
    }
}
