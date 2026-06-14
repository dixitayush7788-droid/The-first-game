using UnityEngine;

public class WantedSystem : MonoBehaviour
{
    // Game variables
    public int currentWantedStars = 0; // 0 se 5 stars tak (GTA Style)
    public bool isSecurityAlertActive = false;
    public float enemyAlertSpeedMultiplier = 1.0f;

    void Start()
    {
        Debug.Log("Cyber-Chor: Security System Activated. Current Stars: " + currentWantedStars);
    }

    // Jab player koi badi chori karega, ye function call hoga
    public void CommitCrime(int crimeSeverity)
    {
        // crimeSeverity: 1 = choti chori, 2 = camera me aana, 3 = guard ko maarna
        currentWantedStars += crimeSeverity;

        // Limit wanted stars to maximum 5
        if (currentWantedStars > 5) currentWantedStars = 5;

        UpdateSecurityStatus();
    }

    // Wanted stars ke hisab se game ka mahaul badlega
    void UpdateSecurityStatus()
    {
        if (currentWantedStars > 0)
        {
            isSecurityAlertActive = true;
        }

        // GTA Style: Har star par dushman ki speed aur aggressive nature badhega
        switch (currentWantedStars)
        {
            case 1:
                enemyAlertSpeedMultiplier = 1.2f;
                Debug.Log("WANTED ★☆☆☆☆: Drones are checking the area!");
                break;
            case 2:
                enemyAlertSpeedMultiplier = 1.5f;
                Debug.Log("WANTED ★★☆☆☆: Security Cameras are tracking your path!");
                break;
            case 3:
                enemyAlertSpeedMultiplier = 1.8f;
                Debug.Log("WANTED ★★★☆☆: Cyber-Hounds (Robo-Dogs) released!");
                break;
            case 4:
                enemyAlertSpeedMultiplier = 2.2f;
                Debug.Log("WANTED ★★★★☆: Elite Tactical Drones incoming!");
                break;
            case 5:
                enemyAlertSpeedMultiplier = 3.0f;
                Debug.Log("WANTED ★★★★★: MAXIMUM SECURITY LOCKDOWN! RUN TO ESCAPE POD!");
                break;
        }
    }

    // Agar player kisi safe zone me chhup jata hai, toh wanted level kam hoga
    public void CoolDownWantedLevel()
    {
        if (currentWantedStars > 0)
        {
            currentWantedStars--;
            UpdateSecurityStatus();
            Debug.Log("Heat is going down. Current Stars: " + currentWantedStars);
        }
        else
        {
            isSecurityAlertActive = false;
            enemyAlertSpeedMultiplier = 1.0f;
            Debug.Log("Status: Clear. You are hidden.");
        }
    }
}
