using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] weapons;
    [SerializeField] private KeyCode[] switchKeys = { KeyCode.Alpha1, KeyCode.Alpha2 };

    private int currentWeaponIndex;

    private void Start()
    {
        SelectWeapon(0);
    }

    private void Update()
    {
        for (int i = 0; i < switchKeys.Length && i < weapons.Length; i++)
        {
            if (Input.GetKeyDown(switchKeys[i]))
            {
                SelectWeapon(i);
                return;
            }
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            SelectWeapon((currentWeaponIndex + 1) % weapons.Length);
        }
        else if (scroll < 0f)
        {
            SelectWeapon((currentWeaponIndex - 1 + weapons.Length) % weapons.Length);
        }
    }

    public Gun GetActiveGun()
    {
        if (weapons == null || weapons.Length == 0)
        {
            return null;
        }

        return weapons[currentWeaponIndex].GetComponent<Gun>();
    }

    private void SelectWeapon(int index)
    {
        if (weapons == null || weapons.Length == 0 || index < 0 || index >= weapons.Length)
        {
            return;
        }

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
            {
                weapons[i].SetActive(i == index);
            }
        }

        currentWeaponIndex = index;
        Gun activeGun = GetActiveGun();
        if (activeGun != null)
        {
            Lab3UI.Instance?.SetActiveGun(activeGun);
        }
    }
}
