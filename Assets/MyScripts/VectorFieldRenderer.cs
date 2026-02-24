using UnityEngine;
using System.Collections.Generic;

public class VectorFieldRenderer : MonoBehaviour
{
    public SandboxManager sandbox;
    public Transform arrowPrefab;

    [Header("Grid Settings")]
    public int xCount = 20;
    public int yCount = 12;
    public float spacing = 0.8f;

    [Header("Visual Settings")]
    public float arrowScaleMultiplier = 0.5f;
    public float maxArrowLength = 1.2f;

    List<Transform> arrows = new List<Transform>();

    void Start()
    {
        GenerateGrid();
    }

    void Update()
    {
        UpdateField();
    }

    void GenerateGrid()
    {
        Camera cam = Camera.main;

        float camHeight = cam.orthographicSize * 2f;
        float camWidth = camHeight * cam.aspect;

        Vector2 bottomLeft = new Vector2(-camWidth / 2f, -camHeight / 2f);

        // Compute counts based on spacing (auto-fills screen)
        xCount = Mathf.CeilToInt(camWidth / spacing) + 1;
        yCount = Mathf.CeilToInt(camHeight / spacing) + 1;

        for (int x = 0; x < xCount; x++)
        {
            for (int y = 0; y < yCount; y++)
            {
                Vector2 pos = bottomLeft + new Vector2(x * spacing, y * spacing);
                Transform arrow = Instantiate(arrowPrefab, pos, Quaternion.identity);
                arrows.Add(arrow);
            }
        }
    }


    void UpdateField()
    {
        foreach (Transform arrow in arrows)
        {
            Vector2 pos = arrow.position;
            Vector2 E = sandbox.ComputeE(pos);

            float magnitude = E.magnitude;

            if (magnitude > 0.0001f)
            {
                float angle = Mathf.Atan2(E.y, E.x) * Mathf.Rad2Deg;
                arrow.rotation = Quaternion.Euler(0, 0, angle);

                float scaled = Mathf.Min(magnitude * arrowScaleMultiplier, maxArrowLength);
                arrow.localScale = new Vector3(scaled, arrow.localScale.y, 1);
            }
        }
    }
}
