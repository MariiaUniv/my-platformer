using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject target;   // платформа, двері, міст

    [Header("Підсвітка")]
    [SerializeField] private GameObject glow;              // дочірнє світло (Light 2D)
    [SerializeField] private SpriteRenderer sprite;        // спрайт кубка/кнопки
    [SerializeField] private Color activeColor = new Color(1f, 0.95f, 0.6f);

    private bool isOn;
    private Color normalColor = Color.white;

    private void Awake()
    {
        if (sprite != null) normalColor = sprite.color;
        UpdateVisual();
    }

    public void Interact()
    {
        isOn = !isOn;
        target.SetActive(isOn);
        UpdateVisual();
    }

    // Світиться, поки міст увімкнений
    private void UpdateVisual()
    {
        if (glow != null) glow.SetActive(isOn);
        if (sprite != null) sprite.color = isOn ? activeColor : normalColor;
    }
}
