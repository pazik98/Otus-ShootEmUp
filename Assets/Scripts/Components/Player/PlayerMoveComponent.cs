using UnityEngine;

namespace ShootEmUp
{
    public class PlayerMoveComponent : MonoBehaviour
    {
        [SerializeField] private MoveComponent moveComponent;
        
        private float _horizontalDirection;
        
        private void Update()
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                _horizontalDirection = -1;
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                _horizontalDirection = 1;
            }
            else
            {
                _horizontalDirection = 0;
            }
        }
        
        private void FixedUpdate()
        {
            moveComponent.MoveByRigidbodyVelocity(new Vector2(_horizontalDirection, 0) * Time.fixedDeltaTime);
        }
    }
}