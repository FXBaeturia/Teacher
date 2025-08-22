using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CondPract1 : MonoBehaviour
{
    [Header("Ejercicio 1 (Fácil)")]
    public bool canJump;
    public bool isJumping;

    [Header("Ejercicio 2 (Medio)")]
    public int score;
    public int requiredScore;
    public bool bonusActive;

    [Header("Ejercicio 3 (Difícil)")]
    public float speed;
    public bool isGrounded;
    public bool isRunning;
    public int stamina;

    [Header("Ejercicio 4 (Muy difícil)")]
    public int health;
    public bool hasShield;
    public bool isPoisoned;
    public bool isInSafeZone;
    public int potions;

    void Start()
    {
       
    }
    private void Update()
    {
        // ==============================
        // EJERCICIO 1
        // Objetivo: Haz que aparezca "Puede saltar"
        // ==============================
        if (canJump && !isJumping)
        {
            Debug.Log("Puede saltar ?");
        }

        // ==============================
        // EJERCICIO 2
        // Objetivo: Haz que aparezca "Victoria"
        // ==============================
        if ((score >= requiredScore && bonusActive) || score >= requiredScore * 2)
        {
            Debug.Log("Victoria ?");
        }

        // ==============================
        // EJERCICIO 3
        // Objetivo: Haz que aparezca "Sprint activo"
        // ==============================
        if (speed > 5f && isGrounded && isRunning && stamina > 0)
        {
            Debug.Log("Sprint activo ?");
        }

        // ==============================
        // EJERCICIO 4
        // Objetivo: Haz que aparezca "Sobrevive"
        // ==============================
        if ((health > 0 && (hasShield || isInSafeZone) && !isPoisoned) || potions > 0)
        {
            Debug.Log("Sobrevive ?");
        }
    }
}
