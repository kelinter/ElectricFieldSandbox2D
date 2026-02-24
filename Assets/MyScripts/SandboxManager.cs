using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SandboxManager : MonoBehaviour
{
    [Header("Prefabs & UI")]
    public Charge chargePrefab;
    public TextMeshProUGUI hudText;

    [Header("Field Settings (educational, not perfect physics)")]
    public float k = 1.0f;          // scaling constant for visualization
    public float epsilon = 0.05f;   // softening to avoid singularity near charge

    [Header("Placement")]
    public int placeMode = +1;      // +1 or -1

    readonly List<Charge> charges = new List<Charge>();
    Camera cam;
    public int ChargeCount => charges.Count;

    // Dragging
    Charge dragging;
    Vector3 dragOffsetWorld;

    public void SetModePositive() => placeMode = +1;
    public void SetModeNegative() => placeMode = -1;

    public bool HasPositive()
    {
        for (int i = 0; i < charges.Count; i++) if (charges[i] != null && charges[i].q > 0) return true;
        return false;
    }

    public bool HasNegative()
    {
        for (int i = 0; i < charges.Count; i++) if (charges[i] != null && charges[i].q < 0) return true;
        return false;
    }


    public void ResetSandbox()
    {
        for (int i = charges.Count - 1; i >= 0; i--)
            if (charges[i] != null) Destroy(charges[i].gameObject);
        charges.Clear();
    }

    void Start()
    {
        cam = Camera.main;
        UpdateHUD(Vector2.zero, Vector2.zero);
    }

    void Update()
    {
        HandleModeKeys();
        HandleMouseInput();

        // Probe at mouse position
        Vector2 mouseWorld = ScreenToWorld2D(Input.mousePosition);
        Vector2 E = ComputeE(mouseWorld);
        UpdateHUD(mouseWorld, E);
    }

    void HandleModeKeys()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) placeMode = +1;
        if (Input.GetKeyDown(KeyCode.Alpha2)) placeMode = -1;

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetSandbox();
        }
    }

    void HandleMouseInput()
    {
        Vector2 mouseWorld = ScreenToWorld2D(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            // Check if clicking on an existing charge (start dragging)
            Charge hit = RaycastCharge(mouseWorld);
            if (hit != null)
            {
                dragging = hit;
                dragOffsetWorld = dragging.transform.position - (Vector3)mouseWorld;
                return;
            }

            // Otherwise place a charge
            PlaceCharge(mouseWorld, placeMode);
        }

        if (Input.GetMouseButton(0) && dragging != null)
        {
            Vector3 target = (Vector3)mouseWorld + dragOffsetWorld;
            dragging.transform.position = new Vector3(target.x, target.y, 0f);
        }

        if (Input.GetMouseButtonUp(0))
        {
            dragging = null;
        }
    }

    void PlaceCharge(Vector2 position, int sign)
    {
        if (chargePrefab == null) return;

        Charge c = Instantiate(chargePrefab, new Vector3(position.x, position.y, 0f), Quaternion.identity);
        c.SetCharge(sign);
        charges.Add(c);
    }

    Charge RaycastCharge(Vector2 worldPos)
    {
        // circle collider on Charge prefab
        Collider2D col = Physics2D.OverlapPoint(worldPos);
        if (col == null) return null;
        return col.GetComponent<Charge>();
    }

    Vector2 ScreenToWorld2D(Vector3 screen)
    {
        Vector3 w = cam.ScreenToWorldPoint(screen);
        return new Vector2(w.x, w.y);
    }

    // Electric field at point p from all charges:
    // E = sum k*q * r / (|r|^3 + eps)
    public Vector2 ComputeE(Vector2 p)
    {
        Vector2 E = Vector2.zero;

        for (int i = 0; i < charges.Count; i++)
        {
            Charge c = charges[i];
            if (c == null) continue;

            Vector2 cp = c.transform.position;
            Vector2 r = p - cp;

            float r2 = r.sqrMagnitude + (epsilon * epsilon);
            float rMag = Mathf.Sqrt(r2);

            // r / |r|^3 = r / (|r|*|r|*|r|)
            float inv = 1.0f / (rMag * r2); // 1/(|r|^3) with epsilon
            E += k * c.q * r * inv;
        }

        return E;
    }

    void UpdateHUD(Vector2 mouseWorld, Vector2 E)
    {
        if (hudText == null) return;

        float Emag = E.magnitude;
        string modeStr = (placeMode > 0) ? "+" : "−";

        hudText.text =
            $"Mode: {modeStr}   (1=+, 2=−, R=reset)\n" +
            $"Mouse: ({mouseWorld.x:F2}, {mouseWorld.y:F2})\n" +
            $"E: ({E.x:F2}, {E.y:F2})   |E|: {Emag:F2}\n" +
            $"Tip: Click to place. Click+drag a charge to move it.";
    }
}
