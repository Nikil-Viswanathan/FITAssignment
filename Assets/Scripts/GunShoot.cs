using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections;

public class GunShoot : MonoBehaviour
{
    public enum FireMode
    {
        TapToShoot,
        Automatic
    }

    public const string FireModePreferenceKey = "GunFireMode";

    public static FireMode SelectedFireMode
    {
        get
        {
            return PlayerPrefs.GetInt(
                FireModePreferenceKey,
                (int)FireMode.TapToShoot) == (int)FireMode.Automatic
                ? FireMode.Automatic
                : FireMode.TapToShoot;
        }
    }

    [Header("Firing Mode")]
    public FireMode fireMode = FireMode.TapToShoot;
    [SerializeField] private bool shootingEnabled = true;

    [Header("Camera")]
    public Camera arCamera;

    [Header("Shooting")]
    public float range = 100f;
    public float automaticFireInterval = 0.2f;
    public int damage = 1;
    public LayerMask hitLayers = ~0;

    [Header("Gun References")]
    public Transform muzzlePoint;
    public AudioSource shootingSound;

    [Header("Effects")]
    public GameObject muzzleFlashPrefab;
    public GameObject hitEffect;
    public LineRenderer bulletLine;

    [Header("Bullet Line")]
    public float bulletLineDuration = 0.08f;
    public float bulletLineWidth = 0.025f;

    [Header("Gun Recoil")]
    public float recoilAmount = 0.1f;
    public float recoilSpeed = 10f;

    private float nextFireTime;
    private Vector3 originalPosition;
    private float recoilOffset;
    private float recoilVelocity;

    private Coroutine tracerCoroutine;

    void Start()
    {
        fireMode = SelectedFireMode;

        originalPosition = transform.localPosition;

        if (bulletLine != null)
        {
            bulletLine.enabled = false;
            bulletLine.useWorldSpace = true;
            bulletLine.startWidth = bulletLineWidth;
            bulletLine.endWidth = bulletLineWidth;
        }
    }

    private void Update()
    {
        HandleRecoil();

        bool fireRequested = false;
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;
            fireRequested |= fireMode == FireMode.Automatic
                ? touch.press.isPressed
                : touch.press.wasPressedThisFrame;
        }

        if (Mouse.current != null)
        {
            fireRequested |= fireMode == FireMode.Automatic
                ? Mouse.current.leftButton.isPressed
                : Mouse.current.leftButton.wasPressedThisFrame;
        }

        if (fireRequested)
            Fire();
    }

    public void SetShootingMode(bool enabled)
    {
        shootingEnabled = enabled;
    }

    public void SetShootingMode(FireMode mode)
    {
        fireMode = mode;
        shootingEnabled = true;
    }

    private void Fire()
    {
        GameManager manager = GameManager.Instance;
        bool isAutomatic = fireMode == FireMode.Automatic;
        if (!shootingEnabled || Time.timeScale <= 0f ||
            (manager != null && (manager.IsPaused || manager.IsGameOver)) ||
            (isAutomatic && Time.time < nextFireTime) ||
            arCamera == null)
            return;

        if (isAutomatic)
            nextFireTime = Time.time + automaticFireInterval;

        TriggerRecoil();

        // Shooting sound
        if (shootingSound != null)
            shootingSound.PlayOneShot(shootingSound.clip);

        // Muzzle flash
       if (muzzleFlashPrefab != null && muzzlePoint != null)
        {
            GameObject flash = Instantiate(
                muzzleFlashPrefab,
                muzzlePoint.position,
                muzzlePoint.rotation,
                muzzlePoint
            );

            flash.transform.localPosition = Vector3.zero;
            flash.transform.localRotation = Quaternion.identity;

            // Explicitly play every particle system in the prefab
            ParticleSystem[] particles =
                flash.GetComponentsInChildren<ParticleSystem>(true);

            foreach (ParticleSystem ps in particles)
            {
                ps.gameObject.SetActive(true);
                ps.Play(true);
            }

            Destroy(flash, 3f);
        }
        else
        {
            Debug.LogError("Muzzle flash prefab or muzzle point is missing!");
        }

        // Shoot from the centre of the AR camera
        Ray ray = arCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 endPoint = ray.origin + ray.direction * range;
        bool hitAlien = false;

        // Detect objects hit by the ray
        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            range,
            hitLayers,
            QueryTriggerInteraction.Ignore))
        {
            endPoint = hit.point;

            // Find enemy health component
            AlienHealth alien =
                hit.collider.GetComponentInParent<AlienHealth>();

            if (alien != null)
            {
                hitAlien = true;
                alien.TakeDamage(damage);
            }

            // Spawn impact effect
            if (hitEffect != null)
            {
                GameObject effect = Instantiate(
                    hitEffect,
                    hit.point,
                    Quaternion.LookRotation(hit.normal)
                );

                Destroy(effect, 3f);
            }
        }

        if (manager != null)
        {
            manager.RecordShot(fireMode, hitAlien);
            if (!hitAlien)
                manager.RecordMiss();
        }

        // Display bullet tracer
        if (bulletLine != null)
        {
            Vector3 startPoint = muzzlePoint != null
                ? muzzlePoint.position
                : transform.position;

            if (tracerCoroutine != null)
                StopCoroutine(tracerCoroutine);

            bulletLine.SetPosition(0, startPoint);
            bulletLine.SetPosition(1, endPoint);
            bulletLine.enabled = true;

            tracerCoroutine = StartCoroutine(HideBulletLine());
        }
    }

    void HandleRecoil()
    {
        float smoothTime = 1f / Mathf.Max(recoilSpeed, 0.01f);
        recoilOffset = Mathf.SmoothDamp(
            recoilOffset,
            0f,
            ref recoilVelocity,
            smoothTime);
        transform.localPosition =
            originalPosition - Vector3.forward * recoilOffset;
    }

    private void TriggerRecoil()
    {
        float shotRecoil = Mathf.Max(0f, recoilAmount);
        recoilOffset = Mathf.Min(
            recoilOffset + shotRecoil,
            shotRecoil * 3f);
        recoilVelocity = 0f;
    }


    IEnumerator HideBulletLine()
    {
        yield return new WaitForSeconds(bulletLineDuration);

        if (bulletLine != null)
            bulletLine.enabled = false;
    }
}
