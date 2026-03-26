using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButtonUI : MonoBehaviour
{
    private GUIStyle buttonStyle;
    private bool stylesInitialized = false;

    void OnGUI()
    {
        if (!stylesInitialized)
        {
            InitializeStyles();
            stylesInitialized = true;
        }

        int w = Screen.width;
        int h = Screen.height;

        float buttonWidth = w * 0.15f;
        float buttonHeight = h * 0.08f;
        
        // Top Right Corner
        Rect buttonRect = new Rect(w - buttonWidth - 20, 20, buttonWidth, buttonHeight);

        if (GUI.Button(buttonRect, "Back", buttonStyle))
        {
            // Load the Config Scene (Assumes Scene 0 is the Config Scene in Build Settings)
            SceneManager.LoadScene(0);
        }
    }

    private void InitializeStyles()
    {
        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = Screen.height / 30;
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.normal.textColor = Color.white;
        
        // Optional: Make it look like a red 'back' button by drawing a colored texture
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, new Color(0.8f, 0.2f, 0.2f, 0.8f));
        tex.Apply();
        buttonStyle.normal.background = tex;
    }
}
