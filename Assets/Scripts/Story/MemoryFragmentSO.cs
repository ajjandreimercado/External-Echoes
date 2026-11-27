using UnityEngine;

namespace EternalEchoes.Story
{
    /// <summary>
    /// Collectible narrative memory fragment discovered during expeditions.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Story/Memory Fragment")]
    public class MemoryFragmentSO : ScriptableObject
    {
        [SerializeField] private string _memoryId;
        [SerializeField] private string _title;
        [TextArea(3, 6)]
        [SerializeField] private string _loreText;
        [SerializeField] private string _grantedStoryFlag;

        public string MemoryId => _memoryId;
        public string Title => _title;
        public string LoreText => _loreText;
        public string GrantedStoryFlag => _grantedStoryFlag;

        public void Configure(string memoryId, string title, string loreText, string grantedStoryFlag)
        {
            _memoryId = memoryId;
            _title = title;
            _loreText = loreText;
            _grantedStoryFlag = grantedStoryFlag;
        }
    }
}
