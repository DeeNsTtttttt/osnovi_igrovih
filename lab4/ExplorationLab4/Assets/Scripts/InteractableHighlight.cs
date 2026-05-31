using UnityEngine;

public class InteractableHighlight : MonoBehaviour
{
    [SerializeField] private Color highlightColor = new Color(1f, 0.86f, 0.18f);

    private Renderer targetRenderer;
    private Color originalColor;

    private void Awake()
    {
        targetRenderer = GetComponentInChildren<Renderer>();
        if (targetRenderer != null)
        {
            originalColor = targetRenderer.material.color;
        }
    }

    public void SetHighlighted(bool highlighted)
    {
        if (targetRenderer == null)
        {
            return;
        }

        targetRenderer.material.color = highlighted ? highlightColor : originalColor;
    }
}
