using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;
public class MeleeCombat : MonoBehaviour
{
  

    public  Animator playerAnim;


    private List< Enemy> enemiesHitThisSwing = new List<Enemy>();
    private bool isAttacking;
    public bool playerIsAttacking => isAttacking;

    public Transform fistPivot;
    [SerializeField] private float attackRange;
    [SerializeField] private LayerMask enemyLayer;

    [SerializeField] private float meleeDamage = 20f;

    public void Start()
    {
        
    }
    public void BeginAttack()
    {

        enemiesHitThisSwing.Clear();

}
    public void DealDamage ()
    {
        Debug.Log("attack dealt");
        Collider[] colliders = Physics.OverlapSphere(fistPivot.position, attackRange, enemyLayer);

        foreach (Collider others in colliders)
        {
            Enemy hitEnemy = others.GetComponentInParent<Enemy>();
            if (hitEnemy != null && !enemiesHitThisSwing.Contains(hitEnemy))
            {
                enemiesHitThisSwing.Add(hitEnemy);
                hitEnemy.TakeDamage(meleeDamage);
            
            
            }
            
        
        }

    
    
    }
    public void EndAttack()
    {
        Debug.Log("attack ended");
        isAttacking = false;
    
    
    }

    public void OnMeleeAttack (InputAction.CallbackContext context)
    {

        if (context.performed && !isAttacking)
        {
            BeginAttack();  
            isAttacking = true;
            playerAnim.SetTrigger("MeleeAttack");

        
        }
    
    
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(fistPivot.position, attackRange);
    }

}
