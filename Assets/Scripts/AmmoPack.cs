using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AmmoPack : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 30;
    [SerializeField] private AudioClip pickupSound;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        WeaponSwitcher switcher = other.GetComponentInParent<WeaponSwitcher>();
        Gun activeGun = switcher != null ? switcher.GetActiveGun() : other.GetComponentInChildren<Gun>();

        if (activeGun == null)
        {
            return;
        }

        activeGun.AddAmmo(ammoAmount);
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        }

        Destroy(gameObject);
    }
}
