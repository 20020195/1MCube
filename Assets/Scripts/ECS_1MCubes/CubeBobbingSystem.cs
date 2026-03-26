using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace ECS_1MCubes
{
    [BurstCompile]
    public partial struct CubeBobbingSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<BobbingData>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float elapsedTime = (float)SystemAPI.Time.ElapsedTime;

            // Using IJobEntity for multithreaded fast iteration over all 1M cubes
            new BobbingJob
            {
                Time = elapsedTime
            }.ScheduleParallel();
        }
    }

    [BurstCompile]
    public partial struct BobbingJob : IJobEntity
    {
        public float Time;

        // IJobEntity automatically queries all entities that have these components.
        // `ref` for write access, `in` for read-only access.
        void Execute(ref LocalTransform transform, in BobbingData bobbingData)
        {
            // Calculate new Y position
            float newY = math.sin((Time * bobbingData.Speed) + bobbingData.StartOffset) * bobbingData.Height;
            
            // Apply it to the transform
            transform.Position.y = newY;
        }
    }
}
