using System.Collections.Generic;
using UnityEngine;

namespace ObstacleCourse.Core
{
    [CreateAssetMenu(fileName = "LevelCatalog_Data", menuName = "ObstacleCourse/Level Catalog Data")]
    public class LevelCatalogData : ScriptableObject
    {
        [SerializeField] private List<LevelConfigData> _levels = new List<LevelConfigData>();

        public List<LevelConfigData> Levels => _levels;

        public LevelConfigData GetLevel(int levelIndex)
        {
            return _levels[levelIndex];
        }

        public bool HasNextLevel(int levelIndex)
        {
            return levelIndex + 1 < _levels.Count;
        }
    }
}
