using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BarraDeVida : MonoBehaviour
{

    [Header("Health Settings")]
    public float maxHealth = 100f; // Vida m�xima del jugador
    public float currentHealth; // Vida actual del jugador
    public Image healthBar; // Referencia a la barra de vida (Image con fillAmount)

    // Escudo
    private float shieldUntil;
    private Color originalHealthBarColor;

    void Start()
    {
        currentHealth = maxHealth; // Inicializar la vida al m�ximo
        if (healthBar != null)
        {
            originalHealthBarColor = healthBar.color;
        }
        UpdateHealthBar(); // Actualizar la barra al inicio

    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TakeDamage(10);
        }
        UpdateHealthBar(); // Actualizar la barra al inicio
    }

    public void ActivateShield()
    {
        shieldUntil = Time.time + 10f;
        UpdateHealthBar();
    }

    public bool TryHeal(float amount)
    {
        if (currentHealth >= maxHealth)
        {
            return false;
        }

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealthBar();
        return true;
    }

    public void TakeDamage(float damageAmount)
    {
        if (Time.time < shieldUntil)
        {
            return;
        }
        currentHealth -= damageAmount; // Reducir la vida
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // Evitar valores negativos
        UpdateHealthBar(); // Actualizar la UI

        if (currentHealth <= 0)
        {
            Die(); // Llamar a la funci�n de muerte si la vida llega a 0
        }
    }

    void UpdateHealthBar()
    {
        
        if (healthBar != null)
        {
            healthBar.color = Time.time < shieldUntil
                ? new Color(0.7f, 0.35f, 1f)
                : originalHealthBarColor;
            healthBar.fillAmount = currentHealth / maxHealth; // Actualizar la barra de vida
        }
    }

    void Die()
    {
        Debug.Log("El jugador ha muerto");
        // Aqu� puedes agregar l�gica adicional como respawn o pantalla de muerte
    }
}