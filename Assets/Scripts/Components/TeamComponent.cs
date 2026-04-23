using UnityEngine;

namespace ShootEmUp
{
    public sealed class TeamComponent : MonoBehaviour
    {
        [SerializeField] private OwnerType ownerType;

        public OwnerType OwnerType => ownerType;
    }
}