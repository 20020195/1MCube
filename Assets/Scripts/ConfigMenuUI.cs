using UnityEngine;
using UnityEngine.SceneManagement;

public class ConfigMenuUI : MonoBehaviour
{
    private GUIStyle labelStyle;
    private GUIStyle buttonStyle;
    private bool stylesInitialized = false;

    private string gridXInput = "1000";
    private string gridYInput = "1000";

    void OnGUI()
    {
        if (!stylesInitialized)
        {
            InitializeStyles();
            stylesInitialized = true;
        }

        int w = Screen.width;
        int h = Screen.height;

        // Title
        Rect titleRect = new Rect(w / 4, h * 0.1f, w / 2, h * 0.1f);
        GUI.Label(titleRect, "1M CUBE DOTS BENCHMARK", labelStyle);

        // Input Fields Area
        float inputWidth = w * 0.2f;
        float inputHeight = h * 0.08f;
        float startY = h * 0.3f;
        float padding = h * 0.05f;

        // Grid X
        GUI.Label(new Rect(w * 0.25f, startY, inputWidth, inputHeight), "Columns (X):", labelStyle);
        gridXInput = GUI.TextField(new Rect(w * 0.5f, startY, inputWidth, inputHeight), gridXInput, buttonStyle);

        // Grid Y
        GUI.Label(new Rect(w * 0.25f, startY + inputHeight + padding, inputWidth, inputHeight), "Rows (Y):", labelStyle);
        gridYInput = GUI.TextField(new Rect(w * 0.5f, startY + inputHeight + padding, inputWidth, inputHeight), gridYInput, buttonStyle);

        // Spawn Button
        float buttonWidth = w * 0.4f;
        float buttonHeight = h * 0.1f;
        float buttonY = startY + (inputHeight + padding) * 2 + padding;

        if (GUI.Button(new Rect((w - buttonWidth) / 2, buttonY, buttonWidth, buttonHeight), "SPAWN CUBES", buttonStyle))
        {
            int gx = 1000;
            int gy = 1000;
            int.TryParse(gridXInput, out gx);
            int.TryParse(gridYInput, out gy);

            StartBenchmark(gx, gy);
        }
    }

    private void StartBenchmark(int gridX, int gridY)
    {
        GlobalConfig.TargetGridSizeX = gridX;
        GlobalConfig.TargetGridSizeY = gridY;
        
        // Load the Main Scene (Assumes Scene 1 is the 1M Cube scene in Build Settings)
        SceneManager.LoadScene(1);
    }

    private void InitializeStyles()
    {
        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = Screen.height / 20;
        labelStyle.alignment = TextAnchor.MiddleCenter;
        labelStyle.fontStyle = FontStyle.Bold;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = Screen.height / 25;
        buttonStyle.fontStyle = FontStyle.Bold;
    }
}
