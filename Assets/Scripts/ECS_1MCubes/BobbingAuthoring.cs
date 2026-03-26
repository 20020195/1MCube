using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace ECS_1MCubes
{
    public struct BobbingData : IComponentData
    {
        public float Speed;
        public float Height;
        // Optionally store the starting Y or a random offset
        public float StartOffset;
    }

    public class BobbingAuthoring : MonoBehaviour
    {
        public float Speed = 2f;
        public float Height = 1f;
        public float StartOffset = 0f;

        class Baker : Baker<BobbingAuthoring>
        {
            public override void Bake(BobbingAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic); // Dynamic because it moves
                
                AddComponent(entity, new BobbingData
                {
                    Speed = authoring.Speed,
                    Height = authoring.Height,
                    StartOffset = authoring.StartOffset
                });
            }
        }
    }
}
