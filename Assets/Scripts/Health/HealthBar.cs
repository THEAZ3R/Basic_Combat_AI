using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health healthComponent;
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Gradient healthGradient;

    [Header("Animation")]
    [SerializeField] private float smoothSpeed = 5f;

    private float targetFillAmount;

    void Start()
    {
        if (healthComponent == null)
            healthComponent = GetComponentInParent<Health>();

        if (healthComponent != null)
        {
            healthComponent.OnHealthChanged.AddListener(UpdateHealthBar);
            UpdateHealthBar(healthComponent.CurrentHealth);
        }
        else
        {
            Debug.LogError("HealthBar: No Health component found!", this);
        }
    }

    void OnDestroy()
    {
        if (healthComponent != null)
            healthComponent.OnHealthChanged.RemoveListener(UpdateHealthBar);
    }

    void Update()
    {
        if (fillImage == null) return;

        fillImage.fillAmount = Mathf.Lerp(
            fillImage.fillAmount,
            targetFillAmount,
            Time.deltaTime * smoothSpeed
        );
    }

    private void UpdateHealthBar(float currentHealth)
    {
        if (healthComponent == null) return;

        float pct = healthComponent.MaxHealth > 0
            ? Mathf.Clamp01(currentHealth / healthComponent.MaxHealth)
            : 0;

        targetFillAmount = pct;

        if (fillImage != null)
        {
            fillImage.color = healthGradient.Evaluate(pct);
        }

        if (healthText != null)
        {
            healthText.text = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(healthComponent.MaxHealth)}";
        }
    }
}   