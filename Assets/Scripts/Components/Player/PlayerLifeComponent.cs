using UnityEngine;

namespace ShootEmUp
{
    public class PlayerLifeComponent : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        
        private void OnEnable()
        {
            gameObject.GetComponent<HitPointsComponent>().OnDead += OnDeath;
        }

        private void OnDisable()
        {
            gameObject.GetComponent<HitPointsComponent>().OnDead -= OnDeath;
        }

        private void OnDeath(GameObject _) => gameManager.FinishGame();
    }
}