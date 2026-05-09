using System;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private string weaponName = "Pistol";

    [Header("Weapon Settings")]
    [SerializeField] private float damage = 20f;
    [SerializeField] private float fireRate = 0.35f;
    [SerializeField] private float range = 80f;
    [SerializeField] private int magazineSize = 12;
    [SerializeField] private int reserveAmmo = 48;
    [SerializeField] private float reloadTime = 1.4f;
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Recoil & Spread")]
    [SerializeField] private float recoilAmount = 1.4f;
    [SerializeField] private float spread = 0.01f;

    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private FPSController controller;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource shootSound;
    [SerializeField] private AudioSource reloadSound;

    private int currentAmmo;
    private float nextFireTime;
    private bool isReloading;
    private float reloadFinishTime;
    private AudioClip generatedShootClip;
    private AudioClip generatedReloadClip;

    public string WeaponName => weaponName;
    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading => isReloading;

    private void Awake()
    {
        currentAmmo = magazineSize;

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (controller == null)
        {
            controller = GetComponentInParent<FPSController>();
        }

        if (shootSound == null)
        {
            shootSound = gameObject.AddComponent<AudioSource>();
            shootSound.playOnAwake = false;
        }

        if (reloadSound == null)
        {
            reloadSound = gameObject.AddComponent<AudioSource>();
            reloadSound.playOnAwake = false;
        }

        generatedShootClip = CreateToneClip(weaponName + "_Shoot", 0.07f, 880f, 0.32f);
        generatedReloadClip = CreateToneClip(weaponName + "_Reload", 0.16f, 220f, 0.18f);
        shootSound.clip = generatedShootClip;
        reloadSound.clip = generatedReloadClip;

        DisableBrokenParticleFlash();
    }

    private void OnEnable()
    {
        isReloading = false;
        Lab3UI.Instance?.SetActiveGun(this);
    }

    private void Update()
    {
        if (isReloading)
        {
            if (Time.unscaledTime >= reloadFinishTime)
            {
                CompleteReload();
            }

            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            TryReload();
        }
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += amount;
        Lab3UI.Instance?.SetActiveGun(this);
    }

    public void TryReload()
    {
        if (!isReloading && currentAmmo < magazineSize && reserveAmmo > 0)
        {
            isReloading = true;
            reloadFinishTime = Time.unscaledTime + reloadTime;
            Lab3UI.Instance?.ShowReloading(true);
            reloadSound?.Play();
        }
    }

    private void Shoot()
    {
        nextFireTime = Time.time + fireRate;

        if (currentAmmo <= 0)
        {
            TryReload();
            return;
        }

        currentAmmo--;
        shootSound?.Play();
        controller?.AddRecoil(recoilAmount);

        Ray ray = CreateSpreadRay();
        if (TryGetValidHit(ray, out RaycastHit hit))
        {
            EnemyTarget enemy = hit.collider.GetComponentInParent<EnemyTarget>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        Debug.DrawRay(ray.origin, ray.direction * range, Color.red, 0.5f);
        Lab3UI.Instance?.SetActiveGun(this);
    }

    private Ray CreateSpreadRay()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        Vector3 direction = playerCamera.transform.forward;
        direction += playerCamera.transform.right * UnityEngine.Random.Range(-spread, spread);
        direction += playerCamera.transform.up * UnityEngine.Random.Range(-spread, spread);
        direction.Normalize();

        return new Ray(playerCamera.transform.position, direction);
    }

    private bool TryGetValidHit(Ray ray, out RaycastHit validHit)
    {
        RaycastHit[] hits = Physics.RaycastAll(ray, range, hitMask, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        Transform playerRoot = controller != null ? controller.transform : transform.root;
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            if (playerRoot != null && hit.collider.transform.IsChildOf(playerRoot) && hit.collider.GetComponentInParent<EnemyTarget>() == null)
            {
                continue;
            }

            validHit = hit;
            return true;
        }

        validHit = default;
        return false;
    }

    private void CompleteReload()
    {
        int needed = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(needed, reserveAmmo);
        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;
        Lab3UI.Instance?.ShowReloading(false);
        Lab3UI.Instance?.SetActiveGun(this);
    }

    private void DisableBrokenParticleFlash()
    {
        if (muzzleFlash == null)
        {
            return;
        }

        muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ParticleSystemRenderer flashRenderer = muzzleFlash.GetComponent<ParticleSystemRenderer>();
        if (flashRenderer != null)
        {
            flashRenderer.enabled = false;
        }
    }

    private AudioClip CreateToneClip(string clipName, float duration, float frequency, float volume)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = 1f - (i / (float)sampleCount);
            float noise = UnityEngine.Random.Range(-0.18f, 0.18f);
            samples[i] = (Mathf.Sin(2f * Mathf.PI * frequency * t) + noise) * volume * envelope;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
