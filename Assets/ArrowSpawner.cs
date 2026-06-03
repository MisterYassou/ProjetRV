using UnityEngine;

/// <summary>
/// Spawne une flèche au notch de l'arc quand le joueur attrape la corde,
/// puis la lance à la release selon le pullAmount.
/// S'abonne à l'event statique BowStringController.OnStringReleased.
/// </summary>
public class ArrowSpawner : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  RÉFÉRENCES PUBLIQUES
    // ──────────────────────────────────────────────
    [Header("Prefab et point de spawn")]
    [Tooltip("Prefab de la flèche (doit avoir ArrowBehaviour)")]
    public GameObject arrowPrefab;

    [Tooltip("Transform du midPointVisualObject sur l'arc (point de spawn de la flèche)")]
    public Transform notch;

    [Header("Force de tir")]
    [Tooltip("Force maximale de la flèche à pull = 1")]
    public float maxLaunchForce = 30f;

    [Tooltip("Force minimale (pour éviter les tirs trop mous)")]
    public float minLaunchForce = 5f;

    // ──────────────────────────────────────────────
    //  ÉTAT INTERNE
    // ──────────────────────────────────────────────
    private GameObject _currentArrow;
    private bool _arrowNocked = false;

    // ──────────────────────────────────────────────
    //  LIFECYCLE — abonnement à l'event de BowStringController
    // ──────────────────────────────────────────────
    private void OnEnable()
    {
        BowStringController.OnStringReleased += Fire;
    }

    private void OnDisable()
    {
        BowStringController.OnStringReleased -= Fire;
    }

    // ──────────────────────────────────────────────
    //  ENCOCHAGE DE LA FLÈCHE
    // ──────────────────────────────────────────────

    /// <summary>
    /// Appelé depuis l'Inspector (SelectEntered sur le XRGrabInteractable du midPointGrabObject)
    /// pour encoche une nouvelle flèche dès que le joueur attrape la corde.
    /// </summary>
    public void NockArrow()
    {
        if (_arrowNocked || arrowPrefab == null || notch == null) return;

        _currentArrow = Instantiate(arrowPrefab, notch.position, notch.rotation);
        _currentArrow.transform.SetParent(notch); // la flèche suit le notch

        // Désactive la physique tant que la flèche est encochée
        Rigidbody rb = _currentArrow.GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        _arrowNocked = true;
    }

    // ──────────────────────────────────────────────
    //  TIR — déclenché par BowStringController.OnStringReleased
    // ──────────────────────────────────────────────

    /// <summary>
    /// Lance la flèche dans la direction du notch avec une force proportionnelle au pull.
    /// </summary>
    private void Fire(float pullAmount)
    {
        if (!_arrowNocked || _currentArrow == null) return;

        // Détache la flèche de l'arc
        _currentArrow.transform.SetParent(null);

        Rigidbody rb = _currentArrow.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;

            // Force interpolée entre min et max selon la tension
            float force = Mathf.Lerp(minLaunchForce, maxLaunchForce, pullAmount);
            rb.AddForce(notch.forward * force, ForceMode.VelocityChange);
        }

        _arrowNocked = false;
        _currentArrow = null;
    }
}
