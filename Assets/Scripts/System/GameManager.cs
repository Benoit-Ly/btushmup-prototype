using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace BTUSHMUP
{
    public class GameManager : MonoBehaviour
    {
        static private GameManager p_Instance;
        static public GameManager Instance
        {
            get { return p_Instance; }
        }

        private int m_PlayerJetLives = 3;
        public int PlayerJetLives
        {
            get { return m_PlayerJetLives; }
        }

        private void Awake()
        {
            p_Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void NotifyJetDeath(PlayerJet playerJet)
        {
            if (m_PlayerJetLives > 0)
            {
                m_PlayerJetLives--;
                StartCoroutine(PlayerDelayedRespawn(playerJet));
            }
            else
            {
                // TODO: Game Over
            }
        }

        IEnumerator PlayerDelayedRespawn(PlayerJet playerJet)
        {
            yield return new WaitForSeconds(1f);

            // TODO: Add respawn effects here
            // TODO: Define spawn point here
            playerJet.transform.position = Vector3.zero;
            playerJet.gameObject.SetActive(true);
            playerJet.EnableInvulnerabilityFrames();
        }
    }
}