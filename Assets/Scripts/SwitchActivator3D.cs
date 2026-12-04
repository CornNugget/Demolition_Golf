using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SwitchActivator3D : MonoBehaviour
{
    public event Action Activated;

    [SerializeField] private Renderer switchRenderer;
    [SerializeField] private GameObject coveringObstacle;
    [SerializeField] private bool showWhileCovered;
    [SerializeField] private Color inactiveColor = Color.red;
    [SerializeField] private Color activeColor = Color.yellow;

    private bool isActivated;

    public bool IsActivated
    {
        get
        {
            return isActivated;
        }
        private set
        {
            isActivated = value;
        }
    }

    private BoxCollider triggerArea;
    private Destructible3D coveringDestructible;

    private void Awake()
    {
        triggerArea = GetComponent<BoxCollider>();

        // Voxel obstacles leave rubble standing after they break, so check "broken" instead of only "gone"
        if (coveringObstacle != null)
        {
            coveringDestructible = coveringObstacle.GetComponent<Destructible3D>();
        }
        triggerArea.isTrigger = true;

        if (switchRenderer == null)
        {
            switchRenderer = GetComponent<Renderer>();
        }

        IsActivated = false;
        RefreshVisuals();
    }

    private void FixedUpdate()
    {
        RefreshVisuals();
    }

    private bool IsCovered()
    {
        if (coveringObstacle == null)
        {
            return false;
        }

        if (coveringObstacle.activeInHierarchy == false)
        {
            return false;
        }

        if (coveringDestructible != null && coveringDestructible.IsBroken == true)
        {
            return false;
        }

        return true;
    }

    private void RefreshVisuals()
    {
        bool covered = IsCovered();

        if (covered == true)
        {
            triggerArea.enabled = false;
        }
        else if (IsActivated == true)
        {
            triggerArea.enabled = false;
        }
        else
        {
            triggerArea.enabled = true;
        }

        if (switchRenderer != null)
        {
            if (covered == true && showWhileCovered == false)
            {
                switchRenderer.enabled = false;
            }
            else
            {
                switchRenderer.enabled = true;
            }

            Material material = switchRenderer.material;

            if (IsActivated == true)
            {
                material.color = activeColor;
                material.SetColor("_EmissionColor", Color.black);
            }
            else
            {
                material.color = inactiveColor;
                material.SetColor("_EmissionColor", inactiveColor * 8f);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryActivate(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryActivate(other);
    }

    private void TryActivate(Collider other)
    {
        if (IsActivated == true)
        {
            return;
        }

        if (IsCovered() == true)
        {
            return;
        }

        GameObject touchingObject;

        if (other.attachedRigidbody != null)
        {
            touchingObject = other.attachedRigidbody.gameObject;
        }
        else
        {
            touchingObject = other.gameObject;
        }

        if (touchingObject.CompareTag("Player") == false)
        {
            return;
        }

        IsActivated = true;
        RefreshVisuals();
        Activated?.Invoke();
        if (GameAnalytics.Instance != null) GameAnalytics.Instance.SwitchActivated(gameObject.name);

        Debug.Log(gameObject.name + " activated!", this);
    }
}
