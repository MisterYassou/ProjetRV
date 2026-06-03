using UnityEngine;

public class TargetHit : MonoBehaviour
{
    [Header("Matériaux")]
    public Renderer bullseyeRenderer;
    public Renderer targetBodyRenderer;
    public Material goldenMaterial;
    public Material goldenBodyMaterial;

    [Header("Particules")]
    public ParticleSystem bullseyeParticles;
    public ParticleSystem hitParticles;

    [Header("Sons")]
    public AudioClip bullseyeSound;
    public AudioClip hitSound;

    private AudioSource audioSource;
    private bool alreadyHit = false;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void OnArrowHit(bool isBullseye)
    {
        if (alreadyHit) return;
        alreadyHit = true;

        if (isBullseye)
        {
            if (bullseyeRenderer != null && goldenMaterial != null)
                bullseyeRenderer.material = goldenMaterial;

            if (targetBodyRenderer != null && goldenBodyMaterial != null)
                targetBodyRenderer.material = goldenBodyMaterial;

            if (bullseyeParticles != null)
                bullseyeParticles.Play();

            if (bullseyeSound != null)
                audioSource.PlayOneShot(bullseyeSound);
        }
        else
        {
            if (hitParticles != null)
                hitParticles.Play();

            if (hitSound != null)
                audioSource.PlayOneShot(hitSound);
        }

        ScoreManager.Instance?.RegisterHit(isBullseye);
    }

    public void ResetTarget()
    {
        alreadyHit = false;
    }
}