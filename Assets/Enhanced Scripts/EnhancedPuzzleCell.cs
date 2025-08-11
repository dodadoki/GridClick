using UnityEngine;
using System.Collections;
using System; 

public class EnhancedPuzzleCell : MonoBehaviour
{
    [Header("Cell Settings")]
    public bool isMarked = false;
    public CellType cellType = CellType.Normal;
    public int colorIndex = 0;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color markedColor = Color.black;
    public Color hoverColor = Color.yellow;
    public Color[] typeColors = { Color.red, Color.blue, Color.green };

    [Header("Animation")]
    public float hoverScale = 1.1f;
    public float animationSpeed = 5f;
    public AnimationCurve pulseCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip hoverSound;

    
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private ThreeRulesGameManager gameManager;

    public int gridX;
    public int gridY;

    
    private Vector3 originalScale;
    private bool isHovered = false;
    private bool isAnimating = false;

    
    public enum CellType
    {
        Normal,
        Red,
        Blue,
        Green,
        Special
    }

    void Start()
    {
        InitializeCell();
    }

    void InitializeCell()
    {
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/Knob.psd");
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        
        gameManager = ThreeRulesGameManager.Instance;
        if (gameManager == null)
            gameManager = FindFirstObjectByType<ThreeRulesGameManager>(); 

        
        originalScale = transform.localScale;

        
        SetupCollider();

        
        UpdateVisual();
    }

    void SetupCollider()
    {
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        if (collider == null)
        {
            collider = gameObject.AddComponent<BoxCollider2D>();
        }
        collider.size = Vector2.one;
    }

    void OnMouseEnter()
    {
        if (gameManager == null || !gameManager.gameActive) return;

        if (!isAnimating)
        {
            isHovered = true;
            StartCoroutine(ScaleAnimation(originalScale * hoverScale));
            PlaySound(hoverSound);
            if (spriteRenderer != null)
            {
                Color targetColor = isMarked ? markedColor : hoverColor;
                spriteRenderer.color = Color.Lerp(spriteRenderer.color, targetColor, 0.5f);
            }
        }
    }

    void OnMouseExit()
    {
        if (isHovered)
        {
            isHovered = false;
            StartCoroutine(ScaleAnimation(originalScale));
            UpdateVisual();
        }
    }

    void OnMouseDown()
    {
        if (gameManager != null && gameManager.gameActive && !isAnimating)
        {
            ToggleCell();
            StartCoroutine(ClickAnimation());
        }
    }

    public void ToggleCell()
    {
        isMarked = !isMarked;
        UpdateVisual();
        PlaySound(clickSound);

        if (gameManager != null)
        {
            
            gameManager.OnCellChanged();
        }

        Debug.Log($"Cell ({gridX}, {gridY}) toggled. IsMarked: {isMarked}, Type: {cellType}");
    }

    public void SetCellType(CellType type)
    {
        cellType = type;
        colorIndex = (int)type;
        UpdateVisual();
    }

    public void SetCellType(int colorIdx)
    {
        colorIndex = Mathf.Clamp(colorIdx, 0, typeColors.Length - 1);
        cellType = (CellType)(colorIdx + 1);
        UpdateVisual();
    }

    void UpdateVisual()
    {
        if (spriteRenderer == null) return;
        Color targetColor;
        if (isMarked)
        {
            if (cellType != CellType.Normal && colorIndex < typeColors.Length)
            {
                targetColor = typeColors[colorIndex];
            }
            else
            {
                targetColor = markedColor;
            }
        }
        else
        {
            targetColor = normalColor;
        }

        if (isHovered && !isMarked)
        {
            targetColor = Color.Lerp(targetColor, hoverColor, 0.3f);
        }
        spriteRenderer.color = targetColor;
    }

    IEnumerator ScaleAnimation(Vector3 targetScale)
    {
        isAnimating = true;
        Vector3 startScale = transform.localScale;
        float elapsedTime = 0;
        float duration = 1f / animationSpeed;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / duration;
            float curveValue = pulseCurve.Evaluate(progress);
            transform.localScale = Vector3.Lerp(startScale, targetScale, curveValue);
            yield return null;
        }
        transform.localScale = targetScale;
        isAnimating = false;
    }

    IEnumerator ClickAnimation()
    {
        Vector3 punchScale = originalScale * 0.8f;
        yield return StartCoroutine(ScaleAnimation(punchScale));
        yield return new WaitForSeconds(0.1f);
        if (!isHovered)
        {
            yield return StartCoroutine(ScaleAnimation(originalScale));
        }
        else
        {
            yield return StartCoroutine(ScaleAnimation(originalScale * hoverScale));
        }
    }

    public IEnumerator PulseAnimation(float duration = 1f)
    {
        Vector3 startScale = transform.localScale;
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / duration;
            float scaleMultiplier = 1f + Mathf.Sin(progress * Mathf.PI * 4) * 0.1f;
            transform.localScale = startScale * scaleMultiplier;
            Color baseColor = spriteRenderer.color;
            float brightness = 1f + Mathf.Sin(progress * Mathf.PI * 4) * 0.3f;
            spriteRenderer.color = baseColor * brightness;
            yield return null;
        }
        transform.localScale = startScale;
        UpdateVisual();
    }

    public void ResetCell()
    {
        isMarked = false;
        cellType = CellType.Normal;
        colorIndex = 0;
        isHovered = false;
        transform.localScale = originalScale;
        UpdateVisual();
    }

    public void SetCoordinates(int x, int y)
    {
        gridX = x;
        gridY = y;
        gameObject.name = $"Cell ({x}, {y})";
    }

    public void RandomizeType()
    {
        int randomType = UnityEngine.Random.Range(1, System.Enum.GetValues(typeof(CellType)).Length);
        SetCellType((CellType)randomType);
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.pitch = UnityEngine.Random.Range(0.8f, 1.2f);
            audioSource.PlayOneShot(clip);
        }
    }

    public void TriggerWinAnimation()
    {
        StartCoroutine(PulseAnimation(2f));
    }

    public void TriggerErrorAnimation()
    {
        StartCoroutine(ErrorShake());
    }

    IEnumerator ErrorShake()
    {
        Vector3 originalPosition = transform.position;
        float shakeAmount = 0.1f;
        float shakeDuration = 0.5f;
        float elapsedTime = 0;
        while (elapsedTime < shakeDuration)
        {
            elapsedTime += Time.deltaTime;
            Vector3 shakeOffset = UnityEngine.Random.insideUnitCircle * shakeAmount;
            transform.position = originalPosition + shakeOffset;
            yield return null;
        }
        transform.position = originalPosition;
    }

    public bool IsEmpty => !isMarked;
    public bool IsColored => cellType != CellType.Normal;
    public Vector2Int GridPosition => new Vector2Int(gridX, gridY);
}
