using UnityEngine;

namespace RailShooter
{
    /// <summary>
    /// Compteur de score affiché en haut de l'écran (OnGUI : aucun asset nécessaire).
    /// Les ennemis et obstacles détruits appellent ScoreCounter.AddScore.
    /// </summary>
    public class ScoreCounter : MonoBehaviour
    {
        private static int s_score;

        [Header("Display")]
        [SerializeField, Min(8)] private int m_fontSize = 32;
        [SerializeField] private Color m_color = Color.white;

        private GUIStyle m_style;

        public static int Score
        {
            get { return s_score; }
        }

        private void Awake()
        {
            s_score = 0;
        }

        public static void AddScore(int amount)
        {
            s_score += amount;
        }

        private void OnGUI()
        {
            if (m_style == null)
            {
                m_style = new GUIStyle(GUI.skin.label);
                m_style.alignment = TextAnchor.UpperCenter;
            }

            m_style.fontSize = m_fontSize;
            m_style.normal.textColor = m_color;

            GUI.Label(new Rect(0f, 10f, Screen.width, m_fontSize * 2f), "Score : " + s_score, m_style);
        }
    }
}
