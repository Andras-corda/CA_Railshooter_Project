using UnityEngine;
using UnityEngine.SceneManagement;

namespace RailShooter
{
    /// <summary>
    /// Menu principal affiché avec OnGUI (aucun asset, aucun event de bouton).
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [Header("Scenes")]
        [SerializeField] private string m_gameSceneName = "GameScene";

        [Header("Display")]
        [SerializeField] private string m_title = "Rail Shooter";
        [SerializeField, Min(8)] private int m_titleFontSize = 48;
        [SerializeField, Min(8)] private int m_buttonFontSize = 24;
        [SerializeField] private Vector2 m_buttonSize = new Vector2(240f, 60f);

        private GUIStyle m_titleStyle;
        private GUIStyle m_buttonStyle;

        private void OnGUI()
        {
            if (m_titleStyle == null)
            {
                m_titleStyle = new GUIStyle(GUI.skin.label);
                m_titleStyle.alignment = TextAnchor.MiddleCenter;
                m_buttonStyle = new GUIStyle(GUI.skin.button);
            }

            m_titleStyle.fontSize = m_titleFontSize;
            m_buttonStyle.fontSize = m_buttonFontSize;

            float centerX = Screen.width * 0.5f;
            float centerY = Screen.height * 0.5f;

            GUI.Label(new Rect(0f, centerY - 160f, Screen.width, 80f), m_title, m_titleStyle);

            Rect playRect = new Rect(centerX - m_buttonSize.x * 0.5f, centerY - m_buttonSize.y, m_buttonSize.x, m_buttonSize.y);
            Rect quitRect = new Rect(playRect.x, centerY + 20f, m_buttonSize.x, m_buttonSize.y);

            if (GUI.Button(playRect, "Jouer", m_buttonStyle))
                Play();

            if (GUI.Button(quitRect, "Quitter", m_buttonStyle))
                Quit();
        }

        private void Play()
        {
            SceneManager.LoadScene(m_gameSceneName);
        }

        private void Quit()
        {
            Debug.Log("MainMenu : quitter", this);
            Application.Quit();
        }
    }
}
