using TMPro;
using UnityEngine;

public class FloatingDamageNumber : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float riseSpeed = 1.5f;
    [SerializeField] private float lifetime = 1f;

    [Header("Appearance")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highDamageColor =
        new Color(1f, 0.75f, 0.2f);

    [SerializeField] private float highDamageThreshold = 20f;

    private TMP_Text damageText;
    private Camera mainCamera;
    private float elapsedTime;
    private Color startingColor;

    private void Awake()
    {
        damageText = GetComponent<TMP_Text>();
        mainCamera = Camera.main;
    }

    public void Initialize(float damage)
    {
        if (damageText == null)
            damageText = GetComponent<TMP_Text>();

        startingColor = damage >= highDamageThreshold
            ? highDamageColor
            : normalColor;

        damageText.text = Mathf.RoundToInt(damage).ToString();
        damageText.color = startingColor;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        transform.position +=
            Vector3.up * riseSpeed * Time.deltaTime;

        if (mainCamera != null)
        {
            transform.rotation = Quaternion.LookRotation(
                transform.position - mainCamera.transform.position
            );
        }

        float alpha = Mathf.Clamp01(1f - elapsedTime / lifetime);

        Color currentColor = startingColor;
        currentColor.a = alpha;
        damageText.color = currentColor;

        if (elapsedTime >= lifetime)
            Destroy(gameObject);
    }
}