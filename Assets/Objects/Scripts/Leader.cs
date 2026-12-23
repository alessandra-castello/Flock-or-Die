//#define USE_ENERGY_FOR_DAMAGE
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading.Tasks;
using Unity.VisualScripting;
using System;

public class Leader : FlockMember {
    private const float healValue = 100000f;
    private PlayerInput playerInput;
    internal Vector3 movementInput;
    private InputAction moveAction;
    [SerializeField] private float strength = 75f;
    [SerializeField] private float rotationStrength = 2f;
    [SerializeField] internal Healthbar healthbar;
    [SerializeField] internal Manabar manabar;
    [SerializeField] internal float maxHealth = 2500000f;
    [SerializeField] internal float currentHealth = 0f;
    [SerializeField] internal float currentMana = 0f;
    private class Skill {
        internal Cooldown cooldownUI;
        internal System.Action<float> skillFunction;
        internal float cooldownValue = 0f;
        internal bool isActive = false;
        internal bool wasInterrupted = false;
        internal string skillName { get { return cooldownUI.skillName; } }
        internal float consumeDuration { get { return cooldownUI.consumeDuration; } }
        internal float rechargeDuration { get { return cooldownUI.rechargeDuration; } }
        internal float strength { get { return cooldownUI.strength; } }

        internal Skill(Cooldown ui, System.Action<float> action) {
            cooldownUI = ui;
            skillFunction = action;
        }

        internal void setActive(InputAction.CallbackContext ctx)  {
            if(ctx.started && Time.timeScale == 0f) return;
            isActive = ctx.phase == InputActionPhase.Started;
        }

        private bool isImpulse() {
            return consumeDuration < Time.fixedDeltaTime;
        }
        
        internal void invokeSkillFunction() {
            float consume = isImpulse() ? 1f : (Time.fixedDeltaTime / consumeDuration);

            if(1f - cooldownValue < consume) isActive = false;

            if(isActive) {
                cooldownValue += consume;
                skillFunction.Invoke(strength * consume);
                if(!cooldownUI.cooldownSound.isPlaying && wasInterrupted) cooldownUI.cooldownSound.Play();
                wasInterrupted = false;
            } else {
                wasInterrupted = true;
                cooldownValue -= Time.fixedDeltaTime / rechargeDuration;
            }
            cooldownValue = Mathf.Clamp(cooldownValue, 0f, 1f);
            cooldownUI.updateCooldown(cooldownValue);
        }
    }
    private List<Skill> skills = new List<Skill>();
    [SerializeField] private Cooldown alignCooldown;
    [SerializeField] private Cooldown cohereCooldown;
    [SerializeField] public Cooldown separateCooldown;
    [SerializeField] internal Terrain terrainPrefab;  
    [SerializeField] private TerrainInstantiator terrainInstantiator;
    internal Terrain currTerrain;
    private Vector3[] antiGravityPoints = {
        new Vector3(Mathf.Sqrt(3f)/2f, 0f, -0.5f), 
        new Vector3(-Mathf.Sqrt(3f)/2f, 0f, -0.5f), 
        new Vector3(0f, 0f, 1f),
        new Vector3(0f, 1.5f, 0f)
    };
    [SerializeField] private float hoverFactor = 0.8f;
    [SerializeField] private float targetHeight = 8f;
    [SerializeField] private Follow followScript;
    [SerializeField] private pauseMenu pauseMenu;
    [SerializeField] private GameObject healFXPrefab;
    [SerializeField] private GameObject impactFXPrefab;
    [SerializeField] private GameObject deathFXPrefab;
    [SerializeField] private GameObject burnFXPrefab;
    [SerializeField] private GameOver gameOverScript;
    internal bool gameOver = false;
    private bool isDead = false;
    private Animator animator;
    internal int PlayerIndex { get { return transform.GetSiblingIndex(); } }
    [SerializeField] Vector3 input;
    private enum ControlsSettings { WASD, Arrows, Gamepad }
    [SerializeField] private ControlsSettings controlsSettings;
    private string deviceName;
    private int myIndex;
    private float lastKineticEnergy;
    [SerializeField] private float minDamage;
    private float highestDamage;
    [SerializeField] private float damageMultiplier;
    [SerializeField] private float poweredUpDamageMul;
    Gamepad myGamepad;

    protected override void Awake() {
        base.Awake();
        currTerrain = terrainPrefab;
        myIndex = PlayerIndex;
    }

    private void Start() {
        maxHealth = flock.flockSize * 10000f;
        minDamage = 2f * flock.flockSize;
        damageMultiplier = 1f / flock.flockSize * 0.75f;
        poweredUpDamageMul = 3f;
        highestDamage = minDamage + (damageMultiplier * poweredUpDamageMul);
        skills.Add(new Skill(alignCooldown, flock.alignBoids));
        skills.Add(new Skill(cohereCooldown, flock.cohereBoids));
        skills.Add(new Skill(separateCooldown, flock.separateBoids));
        playerInputInit();
        animator = GetComponent<Animator>();
        animator.enabled = false;
        strength *= body.mass;
        rotationStrength *= body.mass * body.angularDamping;
        flockDetectorCol.radius = flock.NeighborRadius;
        currentHealth = maxHealth;
        healthbar.updateHealthbar(currentHealth, maxHealth);
        InputSystem.onDeviceChange += deviceDetected;
    }

    private void playerInputInit() {
        playerInput = GetComponent<PlayerInput>();
        playerInput.neverAutoSwitchControlSchemes = true;
        playerInput.actions = Instantiate(playerInput.actions);
        deviceName = PlayerPrefs.HasKey("Player"+myIndex+"DeviceName") ? PlayerPrefs.GetString("Player"+myIndex+"DeviceName")
                    : Gamepad.all.Count > gamepadIndex() ? "Gamepad"
                    : playerInput.defaultControlScheme;
        controlsSettings = (ControlsSettings)Enum.Parse(typeof(ControlsSettings), deviceName);
        setControlsSettings();
        moveAction = playerInput.actions["Move"];
        for(int i = 0; i < skills.Count; i++) {
            Skill s = skills[i];
            InputAction skillAction = playerInput.actions[s.skillName];
            skillAction.started += s.setActive;
            skillAction.canceled += s.setActive;
        }
    }

    private void setControlsSettings() {
        if(controlsSettings == ControlsSettings.Gamepad) {
                if(!(Gamepad.all.Count > gamepadIndex())) {
                    myGamepad = null;
                    if(PlayerPrefs.HasKey("Player"+myIndex+"DeviceName")) return;
                    controlsSettings = (ControlsSettings)myIndex;
                    deviceName = controlsSettings.ToString();
                    playerInput.SwitchCurrentControlScheme(deviceName, Keyboard.current);
                    return;
                }
                myGamepad = Gamepad.all[gamepadIndex()];
                playerInput.SwitchCurrentControlScheme(deviceName, myGamepad);
        }else{
            playerInput.SwitchCurrentControlScheme(deviceName, Keyboard.current);
        }
    }

    private void FixedUpdate() {
        #if USE_ENERGY_FOR_DAMAGE
            lastKineticEnergy = kineticEnergy();
        #endif
        movementInput = !(controlsSettings == ControlsSettings.Gamepad && myGamepad == null) ? moveAction.ReadValue<Vector3>() : Vector3.zero;
        currTerrain = terrainInstantiator.getCurrTerrain(transform.position);
        readControls();
        Vector3 alignDir = flock.alignDir();
        float angle = Mathf.Atan2(alignDir.z, alignDir.x) * Mathf.Rad2Deg;
        skills[0].cooldownUI.cooldownSprite.transform.rotation = Quaternion.Euler(0f, 0f, angle - 45f);
        applyHover();
        foreach(Skill s in skills) s.invokeSkillFunction();
    }

    private void applyHover() { 
        Vector3 gravityForce = Physics.gravity * body.mass;
        Vector3 antiGravityPerAGP = -(gravityForce / antiGravityPoints.Length);
        foreach(Vector3 antiGravityPoint in antiGravityPoints) {
            Vector3 worldP = transform.TransformPoint(antiGravityPoint);
            float terrainHeight = currTerrain.SampleHeight(worldP) + currTerrain.transform.position.y;
            float dist = worldP.y - (targetHeight + terrainHeight);
            float antiGravityFactor = -dist * hoverFactor;
            body.AddForceAtPosition(antiGravityPerAGP * antiGravityFactor, worldP);
        }
    }

    private void readControls() {
        float turnFactor = 0f;
        float forwardFactor = 0f;
        if(myGamepad != null) {
            input = movementInput;
            movementInput.x *= -1f;
            Vector3 movementInputNorm = movementInput.normalized;
            turnFactor = Vector3.Dot(movementInputNorm, transform.right);
            forwardFactor =  Vector3.Dot(movementInputNorm, transform.forward);
        } else {
            if(movementInput.x < 0f) turnFactor = -1f;
            if(movementInput.x > 0f) turnFactor = +1f;
            if(movementInput.z < 0f) forwardFactor = -1f;
            if(movementInput.z > 0f) forwardFactor = +1f;
        }
        body.AddTorque(transform.up * turnFactor * rotationStrength);
        body.AddForce(transform.forward * forwardFactor * strength);
    }

    private float rotKineticEnergy() {
        Quaternion tensor = body.rotation * body.inertiaTensorRotation;
        Vector3 w = Quaternion.Inverse(tensor) * body.angularVelocity;
        Vector3 I = body.inertiaTensor;
        return 0.5f * (I.x * w.x * w.x + I.y * w.y * w.y + I.z * w.z * w.z);
    }

    private float linearkineticEnergy() {
        return 0.5f * body.mass * body.linearVelocity.sqrMagnitude;
    }

    private float kineticEnergy() {
        return linearkineticEnergy() + rotKineticEnergy();
    }

    private async void updateHealth(Boid boid, Vector3 pointOfDamage) {
        if(gameOver) return;
        float damageMul = damageMultiplier;
        if(boid.isPoweredUp) damageMul *= poweredUpDamageMul;
#if USE_ENERGY_FOR_DAMAGE
        float ke = kineticEnergy();
        float bke = boid.kineticEnergy();
        float kineticEnergyDiff = lastKineticEnergy + boid.lastKineticEnergy - (ke + bke);
        lastKineticEnergy = ke;
        boid.lastKineticEnergy = bke;
        kineticEnergyDiff = Mathf.Max(0f, kineticEnergyDiff);
        if(boid.isPoweredUp) boid.losePowerUp();
        float damage = Mathf.Sqrt(kineticEnergyDiff) * damageMul;
#else
        float velocityDiff = (boid.body.linearVelocity - body.linearVelocity).sqrMagnitude;
        float impact = velocityDiff * boid.body.mass;
        if(boid.isPoweredUp) boid.losePowerUp();
        float damage = (impact * damageMul) + minDamage;
#endif  
        if(highestDamage < damage) highestDamage = damage;
        currentHealth -= damage;
        healthbar.updateHealthbar(currentHealth, maxHealth);
        GameObject impactFX = Instantiate(
            impactFXPrefab,
            pointOfDamage,
            Quaternion.identity,
            transform
        );
        float damageFraction = Mathf.InverseLerp(minDamage, highestDamage, damage);
        impactFX.transform.localScale *= Mathf.Lerp(0.25f, 1.5f, damageFraction);
        if(myGamepad != null) {
            int baseDuration = 200;
            baseDuration += (int)(damageFraction * 100f * 4f);
            myGamepad.SetMotorSpeeds(damageFraction, damageFraction);
            await Task.Delay(baseDuration);
            myGamepad.SetMotorSpeeds(0f, 0f);
        }
        if(currentHealth <= 0 && !isDead) {
            isDead = true;
            animator.enabled = true;
            animator.SetTrigger("Death");
            GetComponent<AudioSource>().Play();
        }
    }

    internal void acquirePowerUp() {
        currentHealth = Mathf.Min(currentHealth + healValue, maxHealth);
        healthbar.updateHealthbar(currentHealth, maxHealth);
        GameObject healFX = Instantiate(
                healFXPrefab,
                transform.position,
                Quaternion.identity,
                transform
        );
    }

    private void OnCollisionEnter(Collision collision) {   
        Boid boid = collision.gameObject.GetComponent<Boid>();
        if(!boid) return;
        if(boid.flock == flock) return;
        boid.adrenaline += 1f;
        if(!boid.hitSound.isPlaying) {
            boid.hitSound.pitch = UnityEngine.Random.Range(0.8f, 1.2f);
            boid.hitSound.Play();
        }
        updateHealth(boid, collision.contacts[0].point);
    }

    private void die() {
        if(gameOver) return;
        animator.enabled = false;
        Vector3 deathFXPos = transform.position;
        deathFXPos.y += 1f;
        GameObject deathFX = Instantiate(
            deathFXPrefab,
            deathFXPos,
            Quaternion.identity,
            transform
        );
        hoverFactor = 0f;
        GameObject burnFX = Instantiate(
            burnFXPrefab,
            transform.position,
            Quaternion.identity,
            transform
        );
        playerInput.actions.Disable();
        gameOverScript.gameOver(myIndex);
        pauseMenu.showDeathMenu();
        this.enabled = false;
    }

    private int gamepadIndex() {
        if(myIndex == 0) return 0;
        if(!PlayerPrefs.HasKey("Player0DeviceName")) return myIndex;
        return PlayerPrefs.GetString("Player0DeviceName") == "Gamepad" ? 1 : 0;
    }

    private void deviceDetected(InputDevice device, InputDeviceChange change) {
        if(!(device is Gamepad)) return;
        if(change != InputDeviceChange.Added) {
            if(change == InputDeviceChange.Removed && myGamepad != null) {
                myGamepad = null;
                setControlsSettings();
            }
            return;
        }
        if(myGamepad == null && Gamepad.all.Count > gamepadIndex() && (!PlayerPrefs.HasKey("Player"+myIndex+"DeviceName") || PlayerPrefs.GetString("Player"+myIndex+"DeviceName") == "Gamepad")) {
            controlsSettings = ControlsSettings.Gamepad;
            deviceName = "Gamepad";
            pauseMenu.setDevicesAndSchemes();
            setControlsSettings();
        }
    }

    private void OnDestroy() {
        for(int i = 0; i < skills.Count; i++) {
            Skill s = skills[i];
            InputAction skillAction = playerInput.actions[s.skillName];
            skillAction.started -= s.setActive;
            skillAction.canceled -= s.setActive;
        }
        if(myGamepad != null) myGamepad.ResetHaptics();
        InputSystem.onDeviceChange -= deviceDetected;
        Destroy(playerInput.actions);
    }
}