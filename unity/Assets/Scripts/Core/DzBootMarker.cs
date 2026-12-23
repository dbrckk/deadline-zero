using UnityEngine;

namespace DeadlineZero
{
    /// <summary>Runtime marker placed in Boot.unity; ensures GameRoot exists in the built player.</summary>
    public class DzBootMarker : MonoBehaviour
    {
        private void Awake()
        {
            if (GameRoot.Instance == null)
            {
                GameObject root = new GameObject("GameRoot");
                root.AddComponent<GameRoot>();
            }
        }
    }
}
