using UnityEngine;

namespace MAXSMORRA.Monsters
{
    [DisallowMultipleComponent]
    public class MonsterDataComponent : MonoBehaviour
    {
        public MonsterData data;

        public string MonsterId => data != null ? data.monsterId : "";
        public string MonsterName => data != null ? data.monsterName : "";
    }
}
