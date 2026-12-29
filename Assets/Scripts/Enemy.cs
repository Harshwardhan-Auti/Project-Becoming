using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]private float enemyHealth = 100f;
    private Collider enemyCollider;

    public Animator enemyAnim;


    public void Start()
    {
        enemyCollider = gameObject.GetComponent<Collider>();
        
    }
    public void Update()
    {
      
    }
    public void TakeDamage(float damage)
    {
        Debug.Log("damage registered");
        enemyHealth -= damage;
        enemyHealth = Mathf.Clamp(enemyHealth, 0f, 100f);
        if (enemyHealth == 0)
        {
            Death();

        }
    
    }

    private void Death()
    {

        //play death animation 
        //enemyCollider.enabled = false;
        gameObject.layer = LayerMask.NameToLayer("Dead");
        enemyAnim.SetTrigger("Death");
           

    
    }

    public void DestroyEnemy()
    {

        Destroy(gameObject);
    
    }

    
}
