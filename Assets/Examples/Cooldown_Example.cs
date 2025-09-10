using UnityEngine;

public class Cooldown_Example : MonoBehaviour
{
   private SpriteRenderer spriteRenderer;
   [SerializeField] private float redColorDuration = 1f;

   public float currentTimeInGame;
   public float lastTimeWasDamaged;


   private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        ChangeColorIfNeeded();

    }

    private void ChangeColorIfNeeded()
    {
        currentTimeInGame = Time.time;

        if (currentTimeInGame > lastTimeWasDamaged + redColorDuration)
        {
            if (spriteRenderer.color != Color.white)
            {
                TurnWhite();
            }
        }
    }
        

    public void TakeDamage()
    {
        spriteRenderer.color = Color.red;
        lastTimeWasDamaged = Time.time;

        //Invoke(nameof(TurnWhite), redColorDuration);
    }

    private void TurnWhite()
    {
        spriteRenderer.color = Color.white;
    }
}
