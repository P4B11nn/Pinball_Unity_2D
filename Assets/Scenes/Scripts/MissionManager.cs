using UnityEngine;
using System.Collections.Generic;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;

    [Header("Referencias")]
    public PortalPinball[] portales; // Arrastra tus portales aquí

    private int totalBumpers;
    private int bumpersGolpeados = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Busca todos los bumpers en la escena automáticamente
        Bumper[] encontrados = FindObjectsByType<Bumper>(FindObjectsSortMode.None);
        totalBumpers = encontrados.Length;

        // Nos aseguramos que los portales empiecen apagados
        foreach (var portal in portales)
        {
            portal.DesactivarPortal();
        }

        Debug.Log($"Misión iniciada: {totalBumpers} objetivos.");
    }

    public void RegistrarGolpe()
    {
        bumpersGolpeados++;

        // Verificamos si completamos la misión
        if (bumpersGolpeados >= totalBumpers)
        {
            CompletarMision();
        }
    }

    void CompletarMision()
    {
        Debug.Log("¡MISIÓN COMPLETADA! Abriendo portales...");
        foreach (var portal in portales)
        {
            portal.ActivarPortal();
        }
    }
}