using UnityEngine;

namespace MAXSMORRA.Monsters
{
    [CreateAssetMenu(menuName = "MAXSMORRA/Monster Data", fileName = "MonsterData")]
    public class MonsterData : ScriptableObject
    {
        public string monsterId;
        public string monsterName;
        public string species;
        public string description;
        public string element;
        public string biome;
        public string rarity;
        [Min(1)] public int level = 1;
        [Min(1)] public int health = 100;
        [Min(0)] public int attack;
        [Min(0)] public int defense;
        [Min(0)] public int speed;
        [Min(0)] public int experience;
        public int evolutionStage = 1;
        public string evolutionTarget = "";
        public string[] abilities;
        public string passiveAbility;
        public string preferredDungeon;
        public string preferredHabitat;
        public string visualReferences = "Nenhum spritesheet ou imagem 2D confirmado no workspace; design original.";
    }
}
