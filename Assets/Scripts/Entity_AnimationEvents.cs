using UnityEngine;

public class Entity_AnimationEvents : MonoBehaviour
{
    private Entity entity;
    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    private void DisabeleMovementAndJump()
    {
        entity.EnableMovement(false);
    }

    private void EnableMovementAndJump()
    {
        entity.EnableMovement(true);
    }
    
    private void DamageTargets()
    {
        entity.DamageTargets();
    }
}
      