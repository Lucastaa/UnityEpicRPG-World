using UnityEngine;

/// <summary>
/// Bong mo de lai phia sau khi nhan vat luot: chup lai sprite hien tai roi mo dan.
/// </summary>
public class DashGhost : MonoBehaviour
{
    private const float FadeTime = 0.3f;

    private SpriteRenderer sr;
    private Color startColor;
    private float age;

    public static void Spawn(SpriteRenderer source, Color color)
    {
        GameObject go = new GameObject("DashGhost");
        go.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
        go.transform.localScale = source.transform.lossyScale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = source.sprite;
        sr.flipX = source.flipX;
        sr.sharedMaterial = source.sharedMaterial;
        sr.sortingLayerID = source.sortingLayerID;
        sr.sortingOrder = source.sortingOrder - 1;
        sr.color = color;

        DashGhost ghost = go.AddComponent<DashGhost>();
        ghost.sr = sr;
        ghost.startColor = color;
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= FadeTime)
        {
            Destroy(gameObject);
            return;
        }

        Color c = startColor;
        c.a *= 1f - age / FadeTime;
        sr.color = c;
    }
}
