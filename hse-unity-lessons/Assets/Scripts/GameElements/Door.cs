using Player;
using UnityEngine;

public sealed class Door : MonoBehaviour
{
    private static readonly int IsOpen = Animator.StringToHash("IsOpen");

    [SerializeField]
    private Key key;

    [Header("Animation")]
    [SerializeField]
    private Animator animator;

    [Header("Visual")]
    [SerializeField]
    private Renderer[] renderers;

    [SerializeField]
    private Material openMaterial;

    [SerializeField]
    private Material closedMaterial;

    private bool hasKey;

    private void Awake()
    {
        SetMaterial(closedMaterial);

        hasKey = key == null;
    }

    private void OnEnable()
    {
        if (key == null)
        {
            return;
        }

        key.KeyTook += OnKeyTook;
    }

    private void OnDisable()
    {
        if (key == null)
        {
            return;
        }

        key.KeyTook -= OnKeyTook;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hasKey || !other.TryGetComponent(out PlayerRoot _))
        {
            return;
        }

        animator.SetBool(IsOpen, true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out PlayerRoot _))
        {
            return;
        }

        animator.SetBool(IsOpen, false);
    }

    private void OnKeyTook()
    {
        SetMaterial(openMaterial);
        hasKey = true;
    }

    private void SetMaterial(Material material)
    {
        foreach (var renderer in renderers)
        {
            renderer.sharedMaterial = material;
        }
    }
}
