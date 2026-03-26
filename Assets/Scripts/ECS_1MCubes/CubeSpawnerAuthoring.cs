using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace ECS_1MCubes
{
    public struct CubeSpawnerData : IComponentData
    {
        public Entity Prefab;
        public int GridSizeX;
        public int GridSizeY;
        public float Spacing;
    }

    public class CubeSpawnerAuthoring : MonoBehaviour
    {
        public GameObject Prefab;
        public int GridSizeX = 1000;
        public int GridSizeY = 1000;
        public float Spacing = 1.1f;

        class Baker : Baker<CubeSpawnerAuthoring>
        {
            public override void Bake(CubeSpawnerAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.None);
                
                AddComponent(entity, new CubeSpawnerData
                {
                    Prefab = GetEntity(authoring.Prefab, TransformUsageFlags.Dynamic),
                    GridSizeX = authoring.GridSizeX,
                    GridSizeY = authoring.GridSizeY,
                    Spacing = authoring.Spacing
                });
            }
        }
    }
}
