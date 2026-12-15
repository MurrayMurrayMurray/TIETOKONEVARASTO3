using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnimatedBackground : MonoBehaviour
{
    [Header("Background Color Settings")]
    [SerializeField] private Color colorA = new Color(0.08f, 0.14f, 0.25f); // Deep navy blue
    [SerializeField] private Color colorB = new Color(0.14f, 0.28f, 0.42f); // Soft ocean blue
    [SerializeField] private float colorShiftSpeed = 0.5f;

    [Header("Bubble Settings")]
    [SerializeField] private int bubbleCount = 25;
    [SerializeField] private float minSpeed = 30f;
    [SerializeField] private float maxSpeed = 90f;
    [SerializeField] private float minSize = 20f;
    [SerializeField] private float maxSize = 80f;
    [SerializeField] private Color bubbleColor = new Color(1f, 1f, 1f, 0.12f);

    private Image backgroundImage;
    private RectTransform containerRect;
    private readonly List<BubbleData> bubbles = new List<BubbleData>();

    private class BubbleData
    {
        public RectTransform rect;
        public float speed;
        public float wobbleSpeed;
        public float wobbleAmount;
        public float startX;
        public float timeOffset;
    }

    private void Start()
    {
        // 1. Setup the full-screen background image
        backgroundImage = gameObject.AddComponent<Image>();
        backgroundImage.color = colorA;

        containerRect = GetComponent<RectTransform>();
        containerRect.anchorMin = Vector2.zero;
        containerRect.anchorMax = Vector2.one;
        containerRect.offsetMin = Vector2.zero;
        containerRect.offsetMax = Vector2.zero;

        // 2. Generate a smooth circle sprite via code (works in all Unity versions)
        Sprite circleSprite = CreateCircleSprite(64);

        // 3. Spawn the bubbles
        for (int i = 0; i < bubbleCount; i++)
        {
            CreateBubble(circleSprite);
        }
    }

    private Sprite CreateCircleSprite(int resolution)
    {
        Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.ARGB32, false);
        float center = resolution * 0.5f;
        float radius = center - 1f;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                // Smooth anti-aliased edge
                float alpha = Mathf.Clamp01(radius - dist);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f));
    }

    private void CreateBubble(Sprite sprite)
    {
        GameObject bubbleObj = new GameObject("Bubble", typeof(Image));
        bubbleObj.transform.SetParent(transform, false);

        Image img = bubbleObj.GetComponent<Image>();
        img.sprite = sprite;
        img.color = bubbleColor;
        img.raycastTarget = false;

        RectTransform rect = bubbleObj.GetComponent<RectTransform>();
        float size = Random.Range(minSize, maxSize);
        rect.sizeDelta = new Vector2(size, size);

        float halfWidth = Screen.width * 0.5f;
        float halfHeight = Screen.height * 0.5f;
        float startX = Random.Range(-halfWidth, halfWidth);
        float startY = Random.Range(-halfHeight, halfHeight);

        rect.anchoredPosition = new Vector2(startX, startY);

        bubbles.Add(new BubbleData
        {
            rect = rect,
            speed = Random.Range(minSpeed, maxSpeed),
            wobbleSpeed = Random.Range(1f, 2.5f),
            wobbleAmount = Random.Range(15f, 40f),
            startX = startX,
            timeOffset = Random.Range(0f, 10f)
        });
    }

    private void Update()
    {
        float t = (Mathf.Sin(Time.time * colorShiftSpeed) + 1f) * 0.5f;
        backgroundImage.color = Color.Lerp(colorA, colorB, t);

        float topLimit = (Screen.height * 0.5f) + maxSize;
        float bottomLimit = -(Screen.height * 0.5f) - maxSize;

        foreach (BubbleData b in bubbles)
        {
            Vector2 pos = b.rect.anchoredPosition;
            pos.y += b.speed * Time.deltaTime;
            pos.x = b.startX + Mathf.Sin((Time.time + b.timeOffset) * b.wobbleSpeed) * b.wobbleAmount;

            if (pos.y > topLimit)
            {
                pos.y = bottomLimit;
                b.startX = Random.Range(-Screen.width * 0.5f, Screen.width * 0.5f);
            }

            b.rect.anchoredPosition = pos;
        }
    }
}