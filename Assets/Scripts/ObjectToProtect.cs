using UnityEngine;

public class ObjectToProtect : Entity
{

    private Transform player;

    protected override void Awake()
    {
        base.Awake();
        player = GameObject.FindFirstObjectByType<Player>().transform;
    }

    protected override void Update()
    {

        HandleFlip();
    }

    protected override void HandleFlip()
    {
        // Additional flipping logic for the object to protect

        if (player == null)
            return;

        if (player.transform.position.x > transform.position.x && !facingRight)
            Flip();
        else if (player.transform.position.x < transform.position.x && facingRight)
            Flip();
    }
    
    protected override void Die()
    {
        base.Die();
        UI.instance.ShowGameOverUI();
        // Additional logic for when the object to protect dies
    }

}
