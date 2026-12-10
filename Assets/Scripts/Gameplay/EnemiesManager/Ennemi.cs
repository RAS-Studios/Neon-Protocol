using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Ennemi : MonoBehaviour
{
    [SerializeField] private float vieDeBase = 100f;
    [SerializeField] private float delaiMajChemin = 0.2f; // Recalcule le chemin toutes les 0.2s

    // Événement déclenché à la mort, le WaveManager s'y abonne pour compter les zombies
    public event Action<Ennemi> QuandMort;

    private float vie;
    private bool estMort;
    private Transform cible;
    private NavMeshAgent agent;
    private float prochainMajChemin;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>(); // Récupère le NavMeshAgent
        vie = vieDeBase;
    }

    // Appelé par le WaveManager juste après l'Instantiate
    public void Initialiser(Transform joueur, float multiplicateurVie)
    {
        cible = joueur;
        vie = vieDeBase * multiplicateurVie;
    }

    void Update()
    {
        if (estMort || cible == null || !agent.isOnNavMesh) return;

        if (Time.time >= prochainMajChemin)
        {
            agent.SetDestination(cible.position);
            prochainMajChemin = Time.time + delaiMajChemin;
        }
    }

    public void PrendreDegats(float degats)
    {
        Debug.Log("[Ennemi] dégâts reçus, vie : " + vie);
        if (estMort) return;

        vie -= degats;
        if (vie <= 0f) Mourir();
    }

    private void Mourir()
    {
        estMort = true;
        QuandMort?.Invoke(this);
        Destroy(gameObject);
    }
}