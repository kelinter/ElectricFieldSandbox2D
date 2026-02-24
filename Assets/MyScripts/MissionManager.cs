using TMPro;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    [Header("References")]
    public SandboxManager sandbox;
    public Transform targetStar;              // ⭐ sprite in scene
    public TextMeshProUGUI objectiveText;     // big mission text
    public TextMeshProUGUI statusText;        // live values ("|E| at star...")

    [Header("VFX / Audio (Optional but recommended)")]
    public ParticleSystem successVFX;
    public AudioSource audioSource;
    public AudioClip successClip;

    int missionIndex = 0;

    void Start()
    {
        StartMission(0);
    }

    void Update()
    {
        if (sandbox == null || targetStar == null) return;

        Vector2 p = targetStar.position;
        Vector2 E = sandbox.ComputeE(p);
        float mag = E.magnitude;

        // live status text
        if (statusText != null)
        {
            statusText.text = $"At TARGET:  E=({E.x:F2},{E.y:F2})   |E|={mag:F2}";
        }

        // evaluate current mission
        if (IsMissionComplete(missionIndex, E, mag))
        {
            OnMissionComplete();
        }
    }

    public void StartMission(int index)
    {
        missionIndex = Mathf.Clamp(index, 0, 2);

        if (objectiveText == null) return;

        if (missionIndex == 0)
            objectiveText.text = "MISSION 1: Aim the field at TARGET to the RIGHT →";
        else if (missionIndex == 1)
            objectiveText.text = "MISSION 2: Create a ZERO ZONE at TARGET (make |E| tiny)";
        else
            objectiveText.text = "MISSION 3: Build a DIPOLE (place one + and one − close)";
    }

    bool IsMissionComplete(int index, Vector2 E, float mag)
    {
        if (index == 0)
        {
            // Aim Right: angle between E and (1,0)
            if (mag < 0.05f) return false; // avoid “aiming” with near-zero field
            Vector2 dir = E.normalized;
            float dot = Vector2.Dot(dir, Vector2.right); // 1 means perfectly right
            return dot > 0.95f; // ~18 degrees tolerance
        }

        if (index == 1)
        {
            return mag < 0.25f; // tweak if needed
        }

        // Dipole: has + and −
        return sandbox.HasPositive() && sandbox.HasNegative();
    }

    void OnMissionComplete()
    {
        // prevent repeated triggers: move to next mission immediately
        TriggerSuccessFX();

        if (missionIndex < 2)
            StartMission(missionIndex + 1);
        else
        {
            if (objectiveText != null)
                objectiveText.text = "ALL MISSIONS COMPLETE! 🎉 Keep experimenting!";
        }
    }

    void TriggerSuccessFX()
    {
        if (successVFX != null) successVFX.Play();

        if (audioSource != null && successClip != null)
            audioSource.PlayOneShot(successClip);
    }

    // Optional: connect this to a UI button
    public void NextMission()
    {
        StartMission(Mathf.Min(missionIndex + 1, 2));
    }
}
