using UnityEngine;

public class Charge : MonoBehaviour
{
    // +1 for positive, -1 for negative
    public int q = +1;

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateVisual();
    }

    public void SetCharge(int chargeSign)
    {
        q = (chargeSign >= 0) ? +1 : -1;
        UpdateVisual();
    }

    void UpdateVisual()
    {
        if (sr == null) return;

        // Simple visual: red-ish for +, blue-ish for -
        // (Unity default colors; you can tweak later)
        sr.color = (q > 0) ? new Color(1f, 0.35f, 0.35f) : new Color(0.35f, 0.55f, 1f);
    }
}
