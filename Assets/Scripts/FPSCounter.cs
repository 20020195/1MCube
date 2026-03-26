using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    private float deltaTime = 0.0f;
    private GUIStyle style = new GUIStyle();

    void Awake()
    {
        // Uncap FPS on mobile. Default on Android/iOS is usually 30 FPS to save battery.
        Application.targetFrameRate = 120; // Or 120 if you have a high refresh rate screen
        Camera.main.transform.position = new Vector3 (-GlobalConfig.TargetGridSizeX / 2 - 100, 60 , -GlobalConfig.TargetGridSizeY / 2 - 100);
    }

    void Update()
    {
        // Calculate the moving average of Frame Time
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        int w = Screen.width, h = Screen.height;

        Rect rect = new Rect(10, 10, w, h * 2 / 100);
        style.alignment = TextAnchor.UpperLeft;
        style.fontSize = h * 4 / 100;
        
        float msec = deltaTime * 1000.0f;
        float fps = 1.0f / deltaTime;

        // Change color based on FPS
        if (fps < 30)
            style.normal.textColor = Color.red;
        else if (fps < 60)
            style.normal.textColor = Color.yellow;
        else
            style.normal.textColor = Color.green;

        // Get Memory Info (in MB)
        long totalMemory = System.GC.GetTotalMemory(false) / (1024 * 1024);
        long monoUsed = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() / (1024 * 1024);
        long monoHeap = UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong() / (1024 * 1024);
        long allocatedMemory = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);

        string text = string.Format("FPS: {0:0.} ({1:0.0} ms)\nMemory (GC): {2} MB\nMono (Used/Heap): {3}/{4} MB\nTotal Allocated: {5} MB", 
                                    fps, msec, totalMemory, monoUsed, monoHeap, allocatedMemory);
                                    
        GUI.Label(rect, text, style);
    }
}
