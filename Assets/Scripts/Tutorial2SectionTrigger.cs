using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Tutorial2SectionTrigger : MonoBehaviour
{
    public event Action<int> PlayerEntered;

    [SerializeField] private Tutorial2UI tutorialUI;

    [SerializeField]
    [Range(1, 3)]
    private int sectionNumber = 1;

    private SwitchProgressUI switchProgressUI;
    private MaterialUI materialUI;

    public int SectionNumber
    {
        get
        {
            return sectionNumber;
        }
    }

    private void Awake()
    {
        BoxCollider triggerArea = GetComponent<BoxCollider>();
        triggerArea.isTrigger = true;

        if (sectionNumber == 3)
        {
            switchProgressUI =
                FindFirstObjectByType<SwitchProgressUI>(FindObjectsInactive.Include);

            if (switchProgressUI != null)
            {
                switchProgressUI.gameObject.SetActive(false);
            }
        }

        if (sectionNumber == 2)
        {
            materialUI = FindFirstObjectByType<MaterialUI>(FindObjectsInactive.Include);

            if (materialUI != null)
            {
                materialUI.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.attachedRigidbody == null)
        {
            return;
        }

        GameObject player = other.attachedRigidbody.gameObject;

        if (player.CompareTag("Player") == false)
        {
            return;
        }

        if (sectionNumber == 3 && switchProgressUI != null)
        {
            switchProgressUI.gameObject.SetActive(true);
        }

        if (sectionNumber == 2 && materialUI != null)
        {
            materialUI.gameObject.SetActive(true);
        }

        PlayerEntered?.Invoke(sectionNumber);

        if (tutorialUI == null)
        {
            Debug.LogWarning("Assign Tutorial2UI to this section trigger.", this);
            return;
        }

        tutorialUI.ShowSection(sectionNumber);
    }
}
