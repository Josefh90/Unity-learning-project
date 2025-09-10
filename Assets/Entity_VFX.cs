using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    private Material OriginalMaterial;
    private SpriteRenderer spriteRenderer;

    [SerializeField] private Material onDamageVfxMaterial;
    [SerializeField] private float onDamageVfxDuration = 0.15f;

    private Coroutine onDamageVfxCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        OriginalMaterial = spriteRenderer.material;
    }

    public void PlayOnDamageVfx()
    {
        if (onDamageVfxCoroutine != null)
        {
            StopCoroutine(onDamageVfxCoroutine);
         
        }
       onDamageVfxCoroutine = StartCoroutine(OnDamageVfxCo());
    }
    


    private IEnumerator OnDamageVfxCo()
    {
        spriteRenderer.material = onDamageVfxMaterial;
        yield return new WaitForSeconds(onDamageVfxDuration);
        spriteRenderer.material = OriginalMaterial;
    }

}
