//#define USE_ENERGY_FOR_DAMAGE
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Boid : FlockMember {
    private Renderer rendererComponent; 
    internal float adrenaline = 0f;
    internal AudioSource hitSound;
    internal bool isPoweredUp = false;
    private bool lastIPUValue = false;
    [SerializeField] private float poweredUpScaleMul = 1.5f;
    [SerializeField] internal float poweredUpMassMul = 3.375f;
    [SerializeField] internal float poweredUpSepBuffer;
    internal float PoweredUpSepBuffer { get { return poweredUpSepBuffer; } }
    private Transform meshBody;
    private Material originalMaterial;
    private Color originalColor;
    private Color poweredUpColor;
    [SerializeField] private Material poweredUpMaterial;
    internal float lastKineticEnergy;

    private void Start() {
        meshBody = transform.GetChild(0);
        rendererComponent = meshBody.GetComponent<Renderer>();
        originalMaterial = rendererComponent.material;
        originalColor = originalMaterial.color;
        poweredUpColor = poweredUpMaterial.color;
        hitSound = GetComponent<AudioSource>();
        float baseRadius = flock.BoidRadius;
        float baseSepBuffer = flock.SeparationBuffer;
        poweredUpScaleMul = Mathf.Clamp(poweredUpScaleMul, 1f, flock.NeighborRadius / baseRadius);
        poweredUpSepBuffer = (4f * baseRadius * baseRadius * 
                            ((poweredUpScaleMul * poweredUpScaleMul) - 1f))
                            + (8f * baseRadius * baseSepBuffer * (poweredUpScaleMul - 1f)); 
        if(flock.isPoweredUp) acquirePowerUp();
    }

    private void Update() {
        Color colorToLerp = isPoweredUp ? poweredUpColor : originalColor;
        rendererComponent.material.color = Color.LerpUnclamped(colorToLerp, Color.white, adrenaline);
    }
    
    private void FixedUpdate() {
        #if USE_ENERGY_FOR_DAMAGE 
            lastKineticEnergy = kineticEnergy();
        #endif
        transform.forward = body.linearVelocity;
        adrenaline *= 1 - Time.fixedDeltaTime * 1f;
        if(isPoweredUp != lastIPUValue) {
            lastIPUValue = isPoweredUp;
            if(isPoweredUp) rendererComponent.material = poweredUpMaterial;
            else rendererComponent.material = originalMaterial;
        }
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

    internal float kineticEnergy() {
        return linearkineticEnergy() + rotKineticEnergy();
    }

    internal void acquirePowerUp() {
        if(isPoweredUp) return;
        isPoweredUp = true;         
        flockDetectorCol.radius *= poweredUpScaleMul;
        meshBody.localScale *= poweredUpScaleMul;
        body.mass *= poweredUpMassMul;
        flock.leader.currentMana += 1f/flock.flockSize;
        flock.leader.manabar.updateManabar(flock.leader.currentMana);
    }

    internal void losePowerUp() {
        if(!isPoweredUp) return;
        isPoweredUp = false; 
        flockDetectorCol.radius /= poweredUpScaleMul;
        meshBody.localScale /= poweredUpScaleMul;        
        body.mass /= poweredUpMassMul;
        flock.leader.currentMana -= 1f/flock.flockSize;
        flock.leader.manabar.updateManabar(flock.leader.currentMana);
    }

    private void OnDrawGizmosSelected() {
        if(!Application.isPlaying) return;
        Gizmos.color = Color.blue;
        float neighborRadius;
        if(isPoweredUp) neighborRadius = flock.NeighborRadius * poweredUpScaleMul;
        else neighborRadius = flock.NeighborRadius;
        float neighborDist = neighborRadius * 2f; //GIZMOS FOR NEIGHBOR RANGE IN BLUE AND SEPARATION THRESHOLD IN GREEN
        Gizmos.DrawWireSphere(transform.position, neighborRadius);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + -transform.forward * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + transform.right * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + -transform.right * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + transform.up * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + -transform.up * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + (transform.forward + transform.right).normalized * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + (transform.forward - transform.right).normalized * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + (-transform.forward + transform.right).normalized * neighborDist);
        Gizmos.DrawLine(transform.position, transform.position + (-transform.forward - transform.right).normalized * neighborDist);
        Gizmos.color = Color.green;
        float sepDist;
        if(isPoweredUp) sepDist = Mathf.Sqrt(flock.SquareBoidSepDist + poweredUpSepBuffer);
        else sepDist = Mathf.Sqrt(flock.SquareBoidSepDist);
        float sepRad = sepDist / 2f;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + -transform.forward * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + transform.right * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + -transform.right * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + transform.up * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + -transform.up * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + (transform.forward + transform.right).normalized * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + (transform.forward - transform.right).normalized * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + (-transform.forward + transform.right).normalized * sepDist);
        Gizmos.DrawLine(transform.position, transform.position + (-transform.forward - transform.right).normalized * sepDist);
        Gizmos.DrawWireSphere(transform.position, sepRad);
    }
}