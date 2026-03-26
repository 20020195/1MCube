using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace ECS_1MCubes
{
    // Remove [BurstCompile] here because we need to access UnityEngine.Camera and GlobalConfig which are managed classes.
    public partial class CubeSpawnerSystem : SystemBase
    {
        private int spawnedCount = 0;
        private int totalCubesToSpawn = 0;
        private CubeSpawnerData spawnerData;
        private bool isSpawning = false;
        private const int BATCH_SIZE = 50000;
        private NativeList<Entity> allSpawnedCubes;

        protected override void OnCreate()
        {
            RequireForUpdate<CubeSpawnerData>();
            allSpawnedCubes = new NativeList<Entity>(Allocator.Persistent);
        }

        protected override void OnStartRunning()
        {
            // Reset the spawner state every time the system starts (e.g. scene loaded)
            isSpawning = false;
            spawnedCount = 0;
            totalCubesToSpawn = 0;
            // Clear any old entities from the list just in case
            allSpawnedCubes.Clear();
        }

        protected override void OnDestroy()
        {
            // When the scene unloads or the system is destroyed, clean up the spawned cubes
            if (allSpawnedCubes.IsCreated)
            {
                // Disposing the list but we also need to destroy the actual entities
                EntityManager.DestroyEntity(allSpawnedCubes.AsArray());
                allSpawnedCubes.Dispose();
            }
        }

        protected override void OnUpdate()
        {
            if (!isSpawning)
            {
                // Reset state when a new Spawner Entity is detected
                spawnedCount = 0;
                
                var spawnerEntity = SystemAPI.GetSingletonEntity<CubeSpawnerData>();
                spawnerData = SystemAPI.GetComponent<CubeSpawnerData>(spawnerEntity);

                // Override with values from Config Scene if they exist (greater than 0)
                if (GlobalConfig.TargetGridSizeX > 0 && GlobalConfig.TargetGridSizeY > 0)
                {
                    spawnerData.GridSizeX = GlobalConfig.TargetGridSizeX;
                    spawnerData.GridSizeY = GlobalConfig.TargetGridSizeY;
                }

                totalCubesToSpawn = spawnerData.GridSizeX * spawnerData.GridSizeY;
                spawnedCount = 0;
                isSpawning = true;
                return;
            }

            if (spawnedCount >= totalCubesToSpawn)
            {
                // Finished Spawning
                var spawnerEntity = SystemAPI.GetSingletonEntity<CubeSpawnerData>();
                EntityManager.DestroyEntity(spawnerEntity);
                isSpawning = false;
                spawnedCount = 0;
                totalCubesToSpawn = 0;
                return;
            }

            int spawnThisFrame = math.min(BATCH_SIZE, totalCubesToSpawn - spawnedCount);
            
            // Allocate an array of entities for this batch only
            var instances = new NativeArray<Entity>(spawnThisFrame, Allocator.Temp);
            
            // Instantiate the prefabs batch
            EntityManager.Instantiate(spawnerData.Prefab, instances);

            // Set positions
            for (int i = 0; i < spawnThisFrame; i++)
            {
                int globalIndex = spawnedCount + i;
                int x = globalIndex % spawnerData.GridSizeX;
                int y = globalIndex / spawnerData.GridSizeX;
                
                // Center the grid around origin
                float posX = (x - spawnerData.GridSizeX * 0.5f) * spawnerData.Spacing;
                float posZ = (y - spawnerData.GridSizeY * 0.5f) * spawnerData.Spacing;

                EntityManager.SetComponentData(instances[i], LocalTransform.FromPosition(new float3(posX, 0f, posZ)));
                
                if (EntityManager.HasComponent<BobbingData>(instances[i]))
                {
                    var bobbing = EntityManager.GetComponentData<BobbingData>(instances[i]);
                    bobbing.StartOffset = (posX + posZ) * 0.1f;
                    EntityManager.SetComponentData(instances[i], bobbing);
                }
            }

            // Track these entities so we can clean them up later
            allSpawnedCubes.AddRange(instances);

            instances.Dispose();
            spawnedCount += spawnThisFrame;

        }
    }
}
