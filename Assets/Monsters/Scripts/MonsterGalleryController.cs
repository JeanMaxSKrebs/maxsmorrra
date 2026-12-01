using System.Collections.Generic;
using UnityEngine;

namespace MAXSMORRA.Monsters
{
    public class MonsterGalleryController : MonoBehaviour
    {
        [SerializeField] private MonsterData[] monsters;
        [SerializeField] private Transform displayAnchor;
        [SerializeField] private int pageSize = 5;

        private readonly List<GameObject> currentInstances = new List<GameObject>();
        private int page;

        public void ShowPage(int requestedPage)
        {
            Clear();
            if (monsters == null || monsters.Length == 0) return;

            int pageCount = Mathf.CeilToInt(monsters.Length / (float)pageSize);
            page = Mathf.Clamp(requestedPage, 0, Mathf.Max(0, pageCount - 1));

            int start = page * pageSize;
            for (int i = start; i < Mathf.Min(start + pageSize, monsters.Length); i++)
            {
                var prefab = Resources.Load<GameObject>("Monsters/" + monsters[i].monsterId);
                if (prefab == null) continue;

                float x = (i - start - (pageSize - 1) * 0.5f) * 1.1f;
                Vector3 position = displayAnchor != null ? displayAnchor.position + Vector3.right * x : Vector3.right * x;
                var instance = Instantiate(prefab, position, Quaternion.Euler(0f, 180f, 0f), displayAnchor);
                instance.name = monsters[i].monsterId + " - " + monsters[i].monsterName;
                currentInstances.Add(instance);
            }
        }

        public void NextPage() => ShowPage(page + 1);
        public void PreviousPage() => ShowPage(page - 1);

        private void Clear()
        {
            foreach (var instance in currentInstances)
            {
                if (instance != null) Destroy(instance);
            }
            currentInstances.Clear();
        }

        private void Start() => ShowPage(0);
    }
}
