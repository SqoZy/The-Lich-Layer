using System.Collections;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GunData gunData; // The data for the gun
    [SerializeField] private Transform cam; // The camera that the player is looking through and where the aim is based of
    [SerializeField] private Transform muzzle; // The position of the muzzle
    [SerializeField] private TrailRenderer bulletTrail; // The trail that the bullet will follow
    [SerializeField] private VisualEffect muzzleFlash; // The muzzle flash effect
    [SerializeField] private GameObject muzzleLight; // The light that flashes when the gun is shot
    [SerializeField] private Animator gunAnimator; // The animator for the gun
    [SerializeField] private GunSound gunSounds; // The GunSound component
    [Header("Recoil")]
    [SerializeField][Range(0, 7f)] private float recoilAmountY;
    [SerializeField][Range(0, 7f)] private float recoilAmountX;
    [SerializeField][Range(0, 10f)] private float maxRecoilTime;
    [SerializeField][Range(0, 5f)] private int initialShots;
    private float currentRecoilYPos;
    private float currentRecoilXPos;
    private int shotsFired = 0;

    private BossController bossController; // The BossController component
    private CameraShake cameraShake;
    private GunUI gunUI; // The GunUI component
    private HitmarkerController hitmarkerController;
    private CrosshairController crosshairController;
    private float timeSinceLastShot; // The time since the last shot
    private const float oneSecond = 1f; // The amount of seconds in a second
    private const float minute = 60f; // The amount of seconds in a minute
    private bool isGunReady;
    private bool canAim = true;
    private bool isShooting = false;

    private void Awake()
    {
        cameraShake = FindObjectOfType<CameraShake>();
        bossController = FindObjectOfType<BossController>(); // Find the BossController component in the scene
        gunUI = FindObjectOfType<GunUI>(); // Find the GunUI component in the scene
        hitmarkerController = FindObjectOfType<HitmarkerController>();
        crosshairController = FindObjectOfType<CrosshairController>();
        gunSounds = GetComponent<GunSound>(); // Get the GunSound component
    }

    private void OnEnable()
    {
        gunAnimator.Play("draw", -1, 0f);
        StartCoroutine(WaitForDraw());
        SubscribeInputEvents();
    }

    private IEnumerator WaitForDraw()
    {
        isGunReady = false;
        gunUI.UpdateAmmoCounter(gunData.currentAmmo, gunData.totalAmmo);
        yield return new WaitForSeconds(gunData.drawTime);
        isGunReady = true;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        gunData.reloading = false;
        UnsubscribeInputEvents();
    }

    private void SubscribeInputEvents()
    {
        PlayerController.shootInput += Shoot;
        PlayerController.reloadInput += StartReload;
        PlayerController.SendSpeed += RunAnimation;
        PlayerController.aimInput += StartAim;
        PlayerController.OnPlayerJumpOrLand += HandleJumpOrLand;
    }

    private void UnsubscribeInputEvents()
    {
        PlayerController.shootInput -= Shoot;
        PlayerController.reloadInput -= StartReload;
        PlayerController.SendSpeed -= RunAnimation;
        PlayerController.aimInput -= StartAim;
        PlayerController.OnPlayerJumpOrLand += HandleJumpOrLand;
    }

    private void Start()
    {
        gunData.reloading = false; // Set reloading to false
        StartCoroutine(DelayedUpdateAmmoCounter()); // Delay the initial ammo counter update
        gunData.totalAmmo = gunData.startingAmmo;
        gunData.currentAmmo = gunData.magSize;
    }

    private IEnumerator DelayedUpdateAmmoCounter() // delaying update of ammo counter to avoid null reference exception
    {
        yield return new WaitForEndOfFrame();
        gunUI.UpdateAmmoCounter(gunData.currentAmmo, gunData.totalAmmo);
    }

    private void Update()
    {
        timeSinceLastShot += Time.deltaTime; // Add the time since the last frame to the time since the last shot
        Debug.DrawRay(cam.position, cam.forward * gunData.maxDistance, Color.red);  // Draw a red ray in the scene view to show the direction of the gun
    }

    private void StartReload() // Method for starting the reload of the gun
    {
        if (isGunReady && !gunData.reloading && gunData.totalAmmo > 0) StartCoroutine(Reload()); // Start the coroutine for reloading the gun
    }

    private IEnumerator Reload()
    {
        ReloadEffects();
        gunData.reloading = true;
        yield return new WaitForSeconds(gunData.reloadTime);

        int ammoNeeded = gunData.magSize - gunData.currentAmmo; // Calculate the ammo needed to fill the magazine
        if (gunData.totalAmmo < ammoNeeded)
        {
            gunData.currentAmmo += gunData.totalAmmo;
            gunData.totalAmmo = 0;
        }
        else
        {
            gunData.totalAmmo -= ammoNeeded;
            gunData.currentAmmo = gunData.magSize;
        }

        gunData.reloading = false;
        gunUI.UpdateAmmoCounter(gunData.currentAmmo, gunData.totalAmmo);
    }

    private void ReloadEffects()
    {
        gunAnimator.SetTrigger("reload"); // Set the reload trigger
        gunSounds.PlayReloadSound(); // Play the reload sound
        gunUI.AnimateGunUI(gunUI.ammoRemaining, 75f, 85f, gunData.reloadTime, 1f); // Animate the font size of the ammo counter
    }

    public void AddAmmo(int ammo) // Method for adding ammo to the gun
    {
        gunData.totalAmmo += ammo; // Add the ammo to the total ammo
        gunUI.UpdateAmmoCounter(gunData.currentAmmo, gunData.totalAmmo); // Update the ammo counter
    }

    private bool CanShoot() => isGunReady && gunData.currentAmmo > 0 && !gunData.reloading && timeSinceLastShot >= oneSecond / (gunData.fireRate / minute); // Method for checking if the gun can shoot and checking the fire rate of the gun
    private void Shoot()
    {
        isShooting = !isShooting;
        if (!isShooting)
        {
            shotsFired = 0;
            return;
        }
        if (gunData.currentAmmo <= 0) gunSounds.PlayEmptyMagSound();

        if (CanShoot()) // If the gun can shoot
        {
            if (isShooting && gunData.semiAutomatic) StartCoroutine(ShootContinuously()); // If the gun is semi automatic
            else if (!gunData.semiAutomatic) CreateBullet(); //not semi automatic
        }
    }

    private IEnumerator ShootContinuously()
    {
        while (isShooting && gunData.currentAmmo > 0)
        {
            CreateBullet();
            yield return new WaitForSeconds(oneSecond / (gunData.fireRate / minute));
        }
        shotsFired = 0;
    }

    private void CreateBullet()
    {
        GunShotEffects();


        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hitInfo, gunData.maxDistance))
        {
            if (hitInfo.transform.CompareTag("Mob"))
            {
                hitInfo.transform.GetComponent<MobManager>().TakeDamage(gunData.damage);
                hitmarkerController.ShowHitmarker();
            }
            if (hitInfo.transform.CompareTag("Boss"))
            {
                bossController.TakeDamage(10);
                hitmarkerController.ShowHitmarker();
            }
        }
        gunData.currentAmmo--; // Subtract 1 from the current ammo
        gunUI.UpdateAmmoCounter(gunData.currentAmmo, gunData.totalAmmo); // Update the ammo counter
        gunUI.AnimateGunUI(gunUI.ammoCounter, 75f, 85f, 0.5f, 1f); // Animate the font size of the ammo counter
        timeSinceLastShot = 0; // Reset the time since the last shot
        RecoilMath();
    }

    private void RecoilMath()
    {
        float recoilMultiplier = shotsFired <= initialShots ? 0.5f : 1f; // Reduce recoil for the first few shots

        currentRecoilXPos = (Random.value - .5f) / 2 * recoilAmountX * recoilMultiplier;
        currentRecoilYPos = (Random.value - .5f) / 2 * (timeSinceLastShot >= maxRecoilTime ? recoilAmountY / 4 : recoilAmountY) * recoilMultiplier;

        PlayerLook playerLook = cam.GetComponentInParent<PlayerLook>();
        if (playerLook == null) return;

        playerLook.wantedCameraXRotation -= Mathf.Abs(currentRecoilYPos);
        playerLook.wantedCameraYRotation -= currentRecoilXPos;
        shotsFired++;
    }

    private void GunShotEffects() // Method for when the gun is shot, these are the side effects
    {
        var bullet = Instantiate(bulletTrail, muzzle.position, Quaternion.identity); // Instantiate the bullet trail at the muzzle position
        bullet.AddPosition(muzzle.position); // Add the muzzle position to the bullet trail

        muzzleFlash.Play(); // Play the muzzle flash effect
        muzzleLight.SetActive(true); // Enable the muzzle light

        bullet.transform.position = muzzle.position + (cam.forward * gunData.maxDistance);

        gunAnimator.SetTrigger("shoot");
        gunSounds.PlayShotSound();
        StartCoroutine(cameraShake.Shake(0.0001f));
    }

    private void RunAnimation(float speed) => gunAnimator.SetFloat("moving", speed);


    private void StartAim()
    {
        gunAnimator.SetBool("aiming", canAim);
        if (canAim) gunAnimator.SetTrigger("startAiming");
        crosshairController.SetCrosshairActive(!canAim);
        canAim = !canAim;
    }

    private void HandleJumpOrLand(bool isJumping)
    {
        // if (isJumping)
        // {
        //     gunAnimator.SetTrigger("startJumping");
        //     gunAnimator.SetBool("jumping", true);
        // }
        // else gunAnimator.SetBool("jumping", false);
    }
}
