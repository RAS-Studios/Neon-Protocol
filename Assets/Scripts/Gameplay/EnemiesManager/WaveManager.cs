using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameObject ennemiPrefab;
    [SerializeField] private Transform[] pointsDeSpawn;

    [Header("Réglages des vagues")]
    [SerializeField] private float delaiPremiereVague = 10f;
    [SerializeField] private float delaiEntreVagues = 8f;
    [SerializeField] private float delaiEntreSpawns = 1f;
    [SerializeField] private int zombiesVague1 = 5;
    [SerializeField] private int zombiesParVagueSupp = 3;
    [SerializeField] private float bonusVieParVague = 0.15f; // +15% de PV par vague

    private Transform joueurCible;
    private int numeroVague = 0;
    private int zombiesVivants = 0;

    void Start()
    {
        StartCoroutine(RechercherJoueurEnBoucle());
    }

    IEnumerator RechercherJoueurEnBoucle()
    {
        // Tant que le joueur n'existe pas dans la scène, on le cherche chaque seconde
        while (joueurCible == null)
        {
            GameObject joueurObj = GameObject.FindGameObjectWithTag("Player");

            if (joueurObj != null)
            {
                joueurCible = joueurObj.transform;
                Debug.Log("Joueur trouvé !");
            }
            else
            {
                yield return new WaitForSeconds(1f);
            }
        }

        StartCoroutine(GererVagues());
    }

    IEnumerator GererVagues()
    {
        yield return new WaitForSeconds(delaiPremiereVague);

        while (true)
        {
            numeroVague++;
            Debug.Log("Vague " + numeroVague + " commencée !");

            // On attend la fin du spawn complet de la vague
            yield return StartCoroutine(SpawnVague());

            // Puis que tous les zombies soient morts
            while (zombiesVivants > 0)
                yield return null;

            Debug.Log("Vague " + numeroVague + " terminée !");
            yield return new WaitForSeconds(delaiEntreVagues);
        }
    }

    IEnumerator SpawnVague()
    {
        int nbZombies = zombiesVague1 + (numeroVague - 1) * zombiesParVagueSupp;
        float multiplicateurVie = 1f + (numeroVague - 1) * bonusVieParVague;

        for (int i = 0; i < nbZombies; i++)
        {
            Transform point = pointsDeSpawn[Random.Range(0, pointsDeSpawn.Length)];
            GameObject obj = Instantiate(ennemiPrefab, point.position, point.rotation);

            Ennemi ennemi = obj.GetComponent<Ennemi>();
            ennemi.Initialiser(joueurCible, multiplicateurVie);
            ennemi.QuandMort += QuandEnnemiMort;

            zombiesVivants++;
            yield return new WaitForSeconds(delaiEntreSpawns);
        }
    }

    private void QuandEnnemiMort(Ennemi ennemi)
    {
        ennemi.QuandMort -= QuandEnnemiMort;
        zombiesVivants--;
    }
}