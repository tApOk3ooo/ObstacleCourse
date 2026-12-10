using System.Collections.Generic;
using UnityEngine;

namespace ObstacleCourse.Core
{
    [CreateAssetMenu(fileName = "LevelCatalog_Data", menuName = "ObstacleCourse/Level Catalog Data")]
    public class LevelCatalogData : ScriptableObject
    {
        [SerializeField] private List<LevelConfigData> _levels = new List<LevelConfigData>();

        public List<LevelConfigData> Levels => _levels;
    }
}
