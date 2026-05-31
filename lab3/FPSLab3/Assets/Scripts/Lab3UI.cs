using UnityEngine;

public class Lab3UI : MonoBehaviour
{
    public static Lab3UI Instance { get; private set; }

    private Gun activeGun;
    private int currentHealth = 100;
    private int maxHealth = 100;
    private bool reloading;

    private void Awake()
    {
        Instance = this;
        ShowReloading(false);
    }

    private void Update()
    {
        if (activeGun != null)
        {
            SetActiveGun(activeGun);
        }
    }

    public void SetActiveGun(Gun gun)
    {
        activeGun = gun;
    }

    public void SetHealth(int current, int max)
    {
        currentHealth = current;
        maxHealth = max;
    }

    public void ShowReloading(bool visible)
    {
        reloading = visible;
    }

    private void OnGUI()
    {
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            normal = { textColor = Color.white }
        };

        string weaponName = activeGun != null ? activeGun.WeaponName : "No weapon";
        string ammo = activeGun != null ? $"{activeGun.CurrentAmmo} / {activeGun.ReserveAmmo}" : "-";

        GUI.Label(new Rect(18, 18, 320, 32), weaponName, labelStyle);
        GUI.Label(new Rect(18, 50, 320, 32), "Ammo: " + ammo, labelStyle);
        GUI.Label(new Rect(18, 82, 320, 32), $"HP: {currentHealth} / {maxHealth}", labelStyle);

        GUIStyle crosshairStyle = new GUIStyle(labelStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 32
        };
        GUI.Label(new Rect(Screen.width / 2f - 20f, Screen.height / 2f - 20f, 40f, 40f), "+", crosshairStyle);

        if (reloading)
        {
            GUIStyle reloadStyle = new GUIStyle(labelStyle)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 26
            };
            GUI.Label(new Rect(Screen.width / 2f - 150f, 110f, 300f, 40f), "RELOADING", reloadStyle);
        }
    }
}
