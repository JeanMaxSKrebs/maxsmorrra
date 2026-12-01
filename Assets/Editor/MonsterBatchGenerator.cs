#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using MAXSMORRA.Monsters;

public static class MonsterBatchGenerator
{
    private const string MonsterRoot = "Assets/Monsters";

    [Serializable]
    private class MonsterSpec
    {
        public string id;
        public string name;
        public string species;
        public string description;
        public string element;
        public string biome;
        public string rarity;
        public int health;
        public int attack;
        public int defense;
        public int speed;
        public int experience;
        public string[] abilities;
        public string passive;
        public string dungeon;
        public string habitat;
        public Color primary;
        public Color secondary;
    }

    [Serializable]
    private class CatalogEntry
    {
        public string monsterId;
        public string monsterName;
        public string status;
        public string prefab;
        public string data;
        public string evolutionTarget;
    }

    [Serializable]
    private class CatalogFile
    {
        public int totalPlanned = 101;
        public List<CatalogEntry> monsters = new List<CatalogEntry>();
    }

    [Serializable]
    private class ProgressFile
    {
        public int totalPlanned = 101;
        public List<string> completedIds = new List<string>();
        public List<string> pendingIds = new List<string>();
        public List<string> currentBatch = new List<string>();
        public string nextPendingId;
        public bool completedMonsterCreation;
        public string referenceStatus;
        public string status;
        public List<object> batches = new List<object>();
        public List<string> pendingIssues = new List<string>();
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M051-M060")]
    public static void GenerateBatchM051M060()
    {
        EnsureFolders();
        var specs = BuildSpecsM051M060();
        foreach (var spec in specs) GenerateMonster(spec);
        WriteCatalogM051M060(specs);
        WriteProgressM051M060(specs);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MAXSMORRRA] Lote M051-M060 gerado: 10 modelos 3D reais, prefabs, dados e animacao procedural.");
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M041-M050")]
    public static void GenerateBatchM041M050()
    {
        EnsureFolders();
        var specs = BuildSpecsM041M050();
        foreach (var spec in specs) GenerateMonster(spec);
        WriteCatalogM041M050(specs);
        WriteProgressM041M050(specs);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MAXSMORRRA] Lote M041-M050 gerado: 10 modelos 3D, prefabs, dados e animacao procedural.");
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M031-M040")]
    public static void GenerateBatchM031M040()
    {
        EnsureFolders();
        var specs = BuildSpecsM031M040();
        foreach (var spec in specs) GenerateMonster(spec);
        WriteCatalogM031M040(specs);
        WriteProgressM031M040(specs);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MAXSMORRRA] Lote M031-M040 gerado: 10 modelos 3D, prefabs, dados e animacao procedural.");
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M021-M030")]
    public static void GenerateBatchM021M030()
    {
        EnsureFolders();
        var specs = BuildSpecsM021M030();
        foreach (var spec in specs) GenerateMonster(spec);
        WriteCatalogM021M030(specs);
        WriteProgressM021M030(specs);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MAXSMORRRA] Lote M021-M030 gerado: 10 modelos 3D, prefabs, dados e animacao procedural.");
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M011-M020")]
    public static void GenerateBatchM011M020()
    {
        EnsureFolders();
        var specs = BuildSpecsM011M020();
        foreach (var spec in specs) GenerateMonster(spec);
        WriteCatalogM011M020(specs);
        WriteProgressM011M020(specs);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MAXSMORRRA] Lote M011-M020 gerado: 10 modelos 3D, prefabs, dados e animacao procedural.");
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M001-M010")]
    public static void GenerateBatch()
    {
        EnsureFolders();
        var specs = BuildSpecs();

        foreach (var spec in specs)
        {
            GenerateMonster(spec);
        }

        WriteCatalog(specs);
        WriteProgress(specs);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MAXSMORRA] Lote M001-M010 gerado: 10 modelos 3D, prefabs, dados e animação procedural.");
    }

    private static void EnsureFolders()
    {
        foreach (var relative in new[] { "Models", "Materials", "Textures", "Prefabs", "Scripts", "Animations", "Evolution", "Icons", "Data", "Resources/Monsters" })
        {
            string full = MonsterRoot + "/" + relative;
            if (!AssetDatabase.IsValidFolder(full))
            {
                string parent = MonsterRoot;
                string[] parts = relative.Split('/');
                foreach (var part in parts)
                {
                    string next = parent + "/" + part;
                    if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(parent, part);
                    parent = next;
                }
            }
        }
    }

    private static MonsterSpec[] BuildSpecs()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M001", name="Brumar", species="Golem Nebuloso", description="Guarda de pedra envolto em névoa fria.", element="Gelo", biome="Caverna Glacial", rarity="Comum", health=120, attack=14, defense=18, speed=7, experience=42, abilities=new[]{"Nevoeiro", "Impacto Gélido"}, passive="Pele Fria", dungeon="Cripta do Norte", habitat="Cavernas", primary=Hex("78909C"), secondary=Hex("DCE9F0") },
            new MonsterSpec { id="M002", name="Pyrrik", species="Lagarto Vulcânico", description="Pequeno predador coberto por placas incandescentes.", element="Fogo", biome="Montanha Vulcânica", rarity="Comum", health=105, attack=19, defense=10, speed=12, experience=48, abilities=new[]{"Cauterizar", "Cauda Incandescente"}, passive="Temperatura Alta", dungeon="Fornalha Vermelha", habitat="Lava", primary=Hex("D95D39"), secondary=Hex("F5A623") },
            new MonsterSpec { id="M003", name="Folhurno", species="Bestasírio Verde", description="Guardião quadrúpede formado por raízes entrelaçadas.", element="Natureza", biome="Floresta Antiga", rarity="Comum", health=116, attack=12, defense=16, speed=9, experience=45, abilities=new[]{"Raiz Prendada", "Pólen Curativo"}, passive="Regeneração Raiz", dungeon="Bosque Esmeralda", habitat="Floresta", primary=Hex("4F772D"), secondary=Hex("A7C957") },
            new MonsterSpec { id="M004", name="Voltaris", species="Bípede Elétrico", description="Criatura ágil com antenas que acumulam relâmpagos.", element="Eletrico", biome="Torres da Tempestade", rarity="Incomum", health=96, attack=22, defense=8, speed=18, experience=64, abilities=new[]{"Pulso Volt", "Passo Relâmpago"}, passive="Arco Estático", dungeon="Torre Condutora", habitat="Tempestades", primary=Hex("365DC4"), secondary=Hex("F4D35E") },
            new MonsterSpec { id="M005", name="Arenox", species="Escaravelho das Dunas", description="Besouro blindado que molda areia com suas patas.", element="Terra", biome="Deserto", rarity="Comum", health=132, attack=15, defense=20, speed=8, experience=52, abilities=new[]{"Muralha de Areia", "Ferrão Rochoso"}, passive="Blindagem das Dunas", dungeon="Caverna Subterrânea", habitat="Deserto", primary=Hex("A68A64"), secondary=Hex("DDB892") },
            new MonsterSpec { id="M006", name="Nymora", species="Ser humanoide Aquático", description="Nadadora luminosa com cauda de corrente translúcida.", element="Agua", biome="Recife Profundo", rarity="Incomum", health=108, attack=17, defense=13, speed=15, experience=68, abilities=new[]{"Jato Espiral", "Bolha Guardiã"}, passive="Respiração Lunar", dungeon="Abismo Azul", habitat="Recifes", primary=Hex("247BA0"), secondary=Hex("70C1B3") },
            new MonsterSpec { id="M007", name="Cravél", species="Predador Espinhado", description="Besta pesada com placas ósseas e três espinhos dorsais.", element="Sombrio", biome="Pântano", rarity="Rara", health=145, attack=24, defense=17, speed=10, experience=86, abilities=new[]{"Espinho Corrompido", "Golpe Voraz"}, passive="Pele Sombria", dungeon="Pântano Vazio", habitat="Manguezais", primary=Hex("3D405B"), secondary=Hex("9A8C98") },
            new MonsterSpec { id="M008", name="Celestia", species="Ave Astral", description="Ave pequena com asas cristalinas e halo orbital.", element="Luz", biome="Ruínas Celestes", rarity="Rara", health=98, attack=20, defense=12, speed=17, experience=92, abilities=new[]{"Faisca Solar", "Asas de Aurora"}, passive="Aura Radiante", dungeon="Observatório Caído", habitat="Altitude", primary=Hex("F2E8CF"), secondary=Hex("84A9AC") },
            new MonsterSpec { id="M009", name="Mordrill", species="Pequeno Triturador", description="Criatura de couraça com mandíbulas largas e braços de moagem.", element="Metal", biome="Ruínas Industriais", rarity="Incomum", health=128, attack=21, defense=21, speed=6, experience=72, abilities=new[]{"Compactar", "Mordida Férrea"}, passive="Ferrugem Ativa", dungeon="Oficina Perdida", habitat="Ruínas", primary=Hex("6C757D"), secondary=Hex("C4C4C4") },
            new MonsterSpec { id="M010", name="Sopor", species="Espírito de Sombra", description="Entidade flutuante envolta em véus escuros e olhos móveis.", element="Arcano", biome="Catacumbas", rarity="Épica", health=112, attack=26, defense=14, speed=16, experience=120, abilities=new[]{"Véu Onírico", "Eco Fantasma"}, passive="Quase Imaterial", dungeon="Catacumbas da Lua", habitat="Túneis", primary=Hex("4A4E69"), secondary=Hex("B8BEDD") }
        };
    }

    private static MonsterSpec[] BuildSpecsM011M020()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M011", name="Solnix", species="Lobo Solar", description="Predador de pelagem dourada envolvido por calor silencioso.", element="Fogo", biome="Savanas Calcinadas", rarity="Incomum", health=110, attack=23, defense=12, speed=16, experience=70, abilities=new[]{"Mandíbula Solar", "Passo de Brasas"}, passive="Pele Incandescente", dungeon="Arena do Sol", habitat="Savanas", primary=Hex("D97706"), secondary=Hex("FFD166") },
            new MonsterSpec { id="M012", name="Glacivex", species="Escama Polar", description="Réptil aquático com escamas transparentes e espiral gelada.", element="Gelo", biome="Mar Congelado", rarity="Rara", health=136, attack=20, defense=19, speed=11, experience=88, abilities=new[]{"Espiral Polar", "Escama Fria"}, passive="Deriva Glacial", dungeon="Gélido Submerso", habitat="Mares polares", primary=Hex("77B5D5"), secondary=Hex("E0FBFC") },
            new MonsterSpec { id="M013", name="Mossgrim", species="Titã Musgoso", description="Coletor lento coberto por musgos vivos e cogumelos luminescentes.", element="Natureza", biome="Pantano Verde", rarity="Incomum", health=150, attack=13, defense=22, speed=6, experience=74, abilities=new[]{"Nuvem de Esporos", "Abraço Musgoso"}, passive="Solo Vivo", dungeon="Pântano Sussurrante", habitat="Brejos", primary=Hex("4A7C59"), secondary=Hex("A7C957") },
            new MonsterSpec { id="M014", name="Kairo", species="Felino do Trovão", description="Caçador esguio cuja cauda termina em um nó elétrico.", element="Eletrico", biome="Chapada Tempestuosa", rarity="Rara", health=101, attack=25, defense=11, speed=20, experience=96, abilities=new[]{"Patada Raio", "Carga em Arco"}, passive="Velocidade Estática", dungeon="Vale das Descargas", habitat="Chapadas", primary=Hex("335C81"), secondary=Hex("F4D35E") },
            new MonsterSpec { id="M015", name="Terragon", species="Dorso Rochoso", description="Quadrúpede compacto que transporta cristais vivos nas costas.", element="Terra", biome="Canion Cristalino", rarity="Comum", health=158, attack=17, defense=24, speed=5, experience=58, abilities=new[]{"Impacto Granítico", "Cristalização"}, passive="Casco Mineral", dungeon="Canion das Gemas", habitat="Montanhas", primary=Hex("8D6E63"), secondary=Hex("BFD7EA") },
            new MonsterSpec { id="M016", name="Corallin", species="Polvo Coralino", description="Molusco brilhante com tentáculos que reagiram às correntes oceânicas.", element="Agua", biome="Arrecife Colorido", rarity="Rara", health=118, attack=19, defense=16, speed=14, experience=91, abilities=new[]{"Tentáculo Pressão", "Rebuliço Coral"}, passive="Camuflagem Coralina", dungeon="Abismo Colorido", habitat="Arrecifes", primary=Hex("0087A8"), secondary=Hex("FF6B6B") },
            new MonsterSpec { id="M017", name="Noxara", species="Aranha Umbral", description="Aracnídeo espiralado que costura linhas negras no ar.", element="Sombrio", biome="Floresta Lunar", rarity="Épica", health=124, attack=27, defense=15, speed=17, experience=125, abilities=new[]{"Rede Sombria", "Presa Silenciosa"}, passive="Camuflagem Lunar", dungeon="Bosque Sem Estrelas", habitat="Florestas negras", primary=Hex("2D1E2F"), secondary=Hex("7B2CBF") },
            new MonsterSpec { id="M018", name="Luxwing", species="Inseto Celeste", description="Inseto alado com anéis luminosos que parecem pequenos planetas.", element="Luz", biome="Aurora Alta", rarity="Rara", health=105, attack=22, defense=13, speed=19, experience=93, abilities=new[]{"Pulso Aurora", "Corte Prismático"}, passive="Luz Orbital", dungeon="Torre do Horizonte", habitat="Altitudes", primary=Hex("F7F3E3"), secondary=Hex("69D2E7") },
            new MonsterSpec { id="M019", name="Ferrovul", species="Artropode Industrial", description="Máquina orgânica blindada com pinças feitas de sucata viva.", element="Metal", biome="Fundição Abandonada", rarity="Incomum", health=142, attack=24, defense=20, speed=9, experience=80, abilities=new[]{"Prensa Ferrugem", "Pinça Magnetica"}, passive="Blindagem Modular", dungeon="Fundição Eterna", habitat="Industriais", primary=Hex("68737D"), secondary=Hex("FFB703") },
            new MonsterSpec { id="M020", name="Astralyn", species="Manto Astral", description="Forma flutuante envolta em constelações que giram lentamente.", element="Arcano", biome="Observatório Estelar", rarity="Épica", health=116, attack=28, defense=14, speed=18, experience=128, abilities=new[]{"Gravidade Astral", "Constelação Fugaz"}, passive="Fase Estelar", dungeon="Observatório do Horizonte", habitat="Torre celeste", primary=Hex("3A0CA3"), secondary=Hex("4CC9F0") }
        };
    }

    private static MonsterSpec[] BuildSpecsM051M060()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M051", name="Embermaw", species="Crocodiliano de Magma", description="Crocodilo preto com mandíbula dupla e magma solidificado nas costas.", element="Fogo", biome="Fossas Magmáticas", rarity="Épica", health=176, attack=32, defense=24, speed=9, experience=164, abilities=new[]{"Mandíbula Magmática", "Jato de Cratera"}, passive="Pele Vulcânica", dungeon="Forja Abissal", habitat="Fossas vulcânicas", primary=Hex("651A16"), secondary=Hex("FF5D00") },
            new MonsterSpec { id="M052", name="Cryoseal", species="Foca Polar Blindada", description="Mamífero marinho compacto com cristais gelados ao redor das nadadeiras.", element="Gelo", biome="Mar Congelado Profundo", rarity="Rara", health=158, attack=23, defense=27, speed=12, experience=138, abilities=new[]{"Cauda Congelante", "Cristal de Respiração"}, passive="Tecido Antártico", dungeon="Baía Ocre Gelada", habitat="Plataformas de gelo", primary=Hex("4A8BBE"), secondary=Hex("DDF6FF") },
            new MonsterSpec { id="M053", name="Mycelion", species="Titã Micelial", description="Colosso fungídeo com chapéus luminescentes e raízes motoras sobrepostas.", element="Natureza", biome="Bosque Micelial", rarity="Épica", health=188, attack=24, defense=30, speed=7, experience=170, abilities=new[]{"Explosão de Esporos", "Rede Micelial"}, passive="Solo Vivo", dungeon="Catedral de Fungo", habitat="Florestas subterrâneas", primary=Hex("3B7A57"), secondary=Hex("E9FF70") },
            new MonsterSpec { id="M054", name="Galvanox", species="Quadrúpede Condutor", description="Criatura felina mecânica com núcleo elétrico exposto na coluna.", element="Eletrico", biome="Planície Condutora", rarity="Épica", health=145, attack=35, defense=18, speed=24, experience=168, abilities=new[]{"Coluna Estática", "Investida Galvânica"}, passive="Descarga Recuperadora", dungeon="Caminho do Relâmpago", habitat="Campos eletromagnéticos", primary=Hex("23395B"), secondary=Hex("FFE14D") },
            new MonsterSpec { id="M055", name="Geodeclaw", species="Escorpião Mineral", description="Escorpião pesado cuja cauda sustenta um geodo azulado oscilante.", element="Terra", biome="Desfiladeiro de Geodos", rarity="Rara", health=166, attack=29, defense=28, speed=10, experience=143, abilities=new[]{"Cauda Geodésica", "Pinça Sísmica"}, passive="Casca Cristalina", dungeon="Abismo Mineral", habitat="Desfiladeiros", primary=Hex("5C4033"), secondary=Hex("8BD3DD") },
            new MonsterSpec { id="M056", name="Nautira", species="Náutilo Místico", description="Molusco espiralado com braços translúcidos e concha segmentada luminosa.", element="Agua", biome="Maré Arcana", rarity="Rara", health=151, attack=26, defense=22, speed=15, experience=140, abilities=new[]{"Espiral Oceânica", "Tentáculos Doados"}, passive="Pressão Adaptativa", dungeon="Observatório Marinho", habitat="Oceanos profundos", primary=Hex("1A6693"), secondary=Hex("72F1B8") },
            new MonsterSpec { id="M057", name="Grimowl", species="Coruja Aberrante", description="Ave sombria com máscara óssea, três olhos e penas que viram lâminas.", element="Sombrio", biome="Bosque da Lua Negra", rarity="Épica", health=139, attack=36, defense=17, speed=21, experience=172, abilities=new[]{"Olhar das Sombras", "Penas Laminares"}, passive="Silêncio Noturno", dungeon="Torre dos Últimos Sussurros", habitat="Florestas lunares", primary=Hex("241632"), secondary=Hex("C77DFF") },
            new MonsterSpec { id="M058", name="Sunscarab", species="Besouro Solar", description="Besouro real coberto por escudos dourados e hélices de luz nas asas.", element="Luz", biome="Templo do Meio-Dia", rarity="Rara", health=148, attack=31, defense=20, speed=22, experience=146, abilities=new[]{"Corte Solar", "Escudo Heliado"}, passive="Carga do Dia", dungeon="Santuário Radiante", habitat="Dunas iluminadas", primary=Hex("B68A0B"), secondary=Hex("FFF3B0") },
            new MonsterSpec { id="M059", name="Rivetray", species="Raia Ferramentada", description="Raia aquática blindada com rodas laterais e pistões nas barbatanas.", element="Metal", biome="Arsenal Submerso", rarity="Rara", health=160, attack=28, defense=29, speed=14, experience=152, abilities=new[]{"Cauda de Pistão", "Barragem Ferru"}, passive="Blindagem Hidráulica", dungeon="Docas Mecânicas", habitat="Portos industriais", primary=Hex("536270"), secondary=Hex("AFCBFF") },
            new MonsterSpec { id="M060", name="Nullwyrm", species="Serpente do Vazio", description="Serpente plana e translúcida cercada por anéis que distorcem sua forma.", element="Arcano", biome="Rift Central", rarity="Épica", health=154, attack=37, defense=19, speed=23, experience=180, abilities=new[]{"Anel de Nulidade", "Dobra de Serpente"}, passive="Fase Incerta", dungeon="Poço Sem Eixo", habitat="Fendas dimensionais", primary=Hex("211032"), secondary=Hex("57F3D1") }
        };
    }

    private static MonsterSpec[] BuildSpecsM041M050()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M041", name="Pyrolisk", species="Lagarto de Brasas", description="Lagarto pesado de cauda dupla com veios incandescentes nas escamas.", element="Fogo", biome="Cicatriz Vulcânica", rarity="Rara", health=140, attack=28, defense=20, speed=11, experience=118, abilities=new[]{"Dupla Chama", "Escamas em Brasa"}, passive="Calor Reativo", dungeon="Fissura Ígnea", habitat="Campos vulcânicos", primary=Hex("7F1D1D"), secondary=Hex("FF8C00") },
            new MonsterSpec { id="M042", name="Frostbite", species="Urso Congelante", description="Urso robusto coberto por gelo compacto e fios de geada branca.", element="Gelo", biome="Baía Glacial", rarity="Épica", health=172, attack=25, defense=26, speed=8, experience=150, abilities=new[]{"Abraço de Geada", "Rugido Ártico"}, passive="Bolha Gélida", dungeon="Baía dos Ossos Gelados", habitat="Litorais polares", primary=Hex("6DAEDB"), secondary=Hex("F1FAEE") },
            new MonsterSpec { id="M043", name="Venophyll", species="Flor Predadora", description="Criatura botânica central com pétalas dentadas e raízes ambulantes.", element="Natureza", biome="Jardim Carnívoro", rarity="Rara", health=150, attack=22, defense=23, speed=10, experience=125, abilities=new[]{"Pétala Sedutora", "Néctar Corrosivo"}, passive="Clorofilia Noturna", dungeon="Estufa Selvagem", habitat="Selvas fechadas", primary=Hex("2D6A4F"), secondary=Hex("FF70A6") },
            new MonsterSpec { id="M044", name="Ampereon", species="Pulsar Quadrúpede", description="Predador baixo com bateria torácica visível e patas condutoras.", element="Eletrico", biome="Rede Energizada", rarity="Rara", health=126, attack=30, defense=15, speed=21, experience=130, abilities=new[]{"Descarga Torácica", "Pista de Raios"}, passive="Redistribuição", dungeon="Subestação Oculta", habitat="Linhas de alta tensão", primary=Hex("2F3E46"), secondary=Hex("FFD60A") },
            new MonsterSpec { id="M045", name="Basalith", species="Golem Basáltico", description="Colosso achatado formado por placas negras com fissuras minerais.", element="Terra", biome="Planalto Basáltico", rarity="Épica", health=178, attack=27, defense=29, speed=6, experience=155, abilities=new[]{"Muralha Basáltica", "Fratura Sísmica"}, passive="Densidade Mineral", dungeon="Cantera de Obsidiana", habitat="Planaltos vulcânicos", primary=Hex("343A40"), secondary=Hex("ADB5BD") },
            new MonsterSpec { id="M046", name="Shellwave", species="Tartaruga das Marés", description="Tartaruga enorme com hélice óssea que gira sobre a carapaça.", element="Agua", biome="Arquipélago Azul", rarity="Incomum", health=168, attack=21, defense=25, speed=9, experience=115, abilities=new[]{"Onda Hélice", "Encarapaçada"}, passive="Correnteza Amiga", dungeon="Laguna Giratória", habitat="Ilhas oceânicas", primary=Hex("1976A3"), secondary=Hex("90DBF4") },
            new MonsterSpec { id="M047", name="Duskfang", species="Cão do Eclipse", description="Predador esquelético com mandíbula alongada e marcas lunares abertas.", element="Sombrio", biome="Vale Eclipse", rarity="Épica", health=132, attack=33, defense=16, speed=19, experience=158, abilities=new[]{"Mandíbula Eclipse", "Oculto Silencioso"}, passive="Caçador Lunar", dungeon="Vale Sem Sol", habitat="Vales sombrios", primary=Hex("1B1024"), secondary=Hex("A020F0") },
            new MonsterSpec { id="M048", name="Prismbee", species="Abelha Prismática", description="Inseto real com ferrão cristalino e seis asas transparentes.", element="Luz", biome="Apiário Radiante", rarity="Rara", health=114, attack=29, defense=14, speed=23, experience=122, abilities=new[]{"Ferrão Prisma", "Enxame Luminoso"}, passive="Favo Espectral", dungeon="Colmeia Cristalina", habitat="Jardins altos", primary=Hex("F9C74F"), secondary=Hex("90E0EF") },
            new MonsterSpec { id="M049", name="Gearfin", species="Peixe Mecânico", description="Peixe blindado com hélice lateral e escamas intercambiáveis.", element="Metal", biome="Represa Industrial", rarity="Rara", health=146, attack=26, defense=27, speed=12, experience=134, abilities=new[]{"Mordida Ferramental", "Hélice Cortante"}, passive="Flutuação Modular", dungeon="Represa Defunta", habitat="Canais industriais", primary=Hex("4D565E"), secondary=Hex("C8D0D8") },
            new MonsterSpec { id="M050", name="Voidloom", species="Aranha Dimensional", description="Aracnídeo translúcido sustentado por oito fios que dobram o espaço.", element="Arcano", biome="Trama do Vazio", rarity="Épica", health=137, attack=34, defense=18, speed=20, experience=162, abilities=new[]{"Teia Rift", "Suspensão Dimensional"}, passive="Oito Pontos", dungeon="Tecelagem Infinita", habitat="Fendas arcanas", primary=Hex("19002E"), secondary=Hex("00F5D4") }
        };
    }

    private static MonsterSpec[] BuildSpecsM031M040()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M031", name="Vulkarn", species="Caranguejo do Núcleo", description="Crustáceo escuro com concha de obsidiana e duas pinças em brasa.", element="Fogo", biome="Caldeira Negra", rarity="Rara", health=144, attack=27, defense=23, speed=8, experience=104, abilities=new[]{"Pinças Magmáticas", "Ondas de Calor"}, passive="Casca Vulcânica", dungeon="Núcleo de Obsidiana", habitat="Cavernas magmáticas", primary=Hex("6F1D1B"), secondary=Hex("FF6D00") },
            new MonsterSpec { id="M032", name="Borealis", species="Morsa Boreal", description="Grande nadador polar com presas prismáticas e guelras luminosas.", element="Gelo", biome="Mar Boreal", rarity="Incomum", health=148, attack=18, defense=21, speed=10, experience=80, abilities=new[]{"Gelo Rompente", "Presas de Cristal"}, passive="Dermes Polar", dungeon="Fenda Boreal", habitat="Mares gelados", primary=Hex("8ECAE6"), secondary=Hex("EDF6F9") },
            new MonsterSpec { id="M033", name="Thornback", species="Javali Espinhento", description="Quadrúpede robusto coberto por espinhos de casca viva.", element="Natureza", biome="Mangue Ancestral", rarity="Rara", health=156, attack=21, defense=24, speed=9, experience=106, abilities=new[]{"Carga Espinhosa", "Selva Rebrota"}, passive="Carapaça Verde", dungeon="Mangue do Ciclo", habitat="Manguezais antigos", primary=Hex("386641"), secondary=Hex("A7C957") },
            new MonsterSpec { id="M034", name="Stormule", species="Molusco Tempestuoso", description="Criatura úmida com ventosas condutoras e tentáculos arcos-elétricos.", element="Eletrico", biome="Lago da Tempestade", rarity="Épica", health=118, attack=29, defense=15, speed=18, experience=138, abilities=new[]{"Tentáculo Condutor", "Chuva Estática"}, passive="Supercondução", dungeon="Poço da Tempestade", habitat="Lagunas elétricas", primary=Hex("274C77"), secondary=Hex("FFE66D") },
            new MonsterSpec { id="M035", name="Quarzard", species="Lagarto Geodésico", description="Réptil compacto com geodos nas costas que concentram vibrações.", element="Terra", biome="Campos de Quartzo", rarity="Rara", health=152, attack=20, defense=26, speed=7, experience=109, abilities=new[]{"Garfada Sísmica", "Cúpula Quarzítica"}, passive="Casca Cristalina", dungeon="Galeria de Quartzo", habitat="Campos minerais", primary=Hex("7F5539"), secondary=Hex("BDE0FE") },
            new MonsterSpec { id="M036", name="Pelagryn", species="Cavaleiro das Correntes", description="Predador aquático com focinho alongado e leme caudal redondo.", element="Agua", biome="Correnteza Azul", rarity="Rara", health=126, attack=24, defense=18, speed=17, experience=112, abilities=new[]{"Cauda Turbilhão", "Investida Dorsal"}, passive="Fluxo Hidrodinâmico", dungeon="Canal Abissal", habitat="Rios oceânicos", primary=Hex("126E82"), secondary=Hex("48CAE4") },
            new MonsterSpec { id="M037", name="Vesperak", species="Coruja do Crepúsculo", description="Ave ombrática com máscara facial curva e asas divididas em véus.", element="Sombrio", biome="Candeias Negras", rarity="Épica", health=119, attack=30, defense=14, speed=20, experience=148, abilities=new[]{"Visão Eclipsada", "Véu da Penumbra"}, passive="Caça Crepuscular", dungeon="Torre do Último Dia", habitat="Florestas ao entardecer", primary=Hex("31213F"), secondary=Hex("9D4EDD") },
            new MonsterSpec { id="M038", name="Heliora", species="Lagartixa Aurora", description="Lagarto ágil cuja crista captura luz em fragmentos cintilantes.", element="Luz", biome="Arco da Aurora", rarity="Rara", health=110, attack=26, defense=16, speed=22, experience=116, abilities=new[]{"Crista Prismática", "Arrasto Luminoso"}, passive="Refração Solar", dungeon="Caverna Irisada", habitat="Rochedos iluminados", primary=Hex("F4A261"), secondary=Hex("FFF7AD") },
            new MonsterSpec { id="M039", name="Cogwraith", species="Vigia Mecanimal", description="Estrutura mecânica orgânica com engrenagem central e garras rebatidas.", element="Metal", biome="Oficina Fantasma", rarity="Rara", health=162, attack=24, defense=28, speed=6, experience=120, abilities=new[]{"Garra de Engrenagem", "Pulso Laminado"}, passive="Mecânica Persistente", dungeon="Oficina Espectral", habitat="Instalações abandonadas", primary=Hex("495057"), secondary=Hex("ADB5BD") },
            new MonsterSpec { id="M040", name="Nyxvault", species="Cofre Dimensional", description="Entidade cúbica flutuante cuja face possui um vazio e uma chave astral.", element="Arcano", biome="Arquivo Rift", rarity="Épica", health=123, attack=32, defense=17, speed=19, experience=152, abilities=new[]{"Chave Dimensional", "Cofre Onírico"}, passive="Fecho Estelar", dungeon="Arquivo Infinito", habitat="Fendas dimensionais", primary=Hex("240046"), secondary=Hex("00D4FF") }
        };
    }

    private static MonsterSpec[] BuildSpecsM021M030()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M021", name="Cindrak", species="Crustáceo Vulcânico", description="Crustáceo pesado com pinças aquecidas por veios de lava.", element="Fogo", biome="Costa Ígnea", rarity="Rara", health=139, attack=26, defense=21, speed=8, experience=98, abilities=new[]{"Pinça Vulcânica", "Casca Fervente"}, passive="Forja Interior", dungeon="Caldeira Submersa", habitat="Costas vulcânicas", primary=Hex("A63D40"), secondary=Hex("FF7B00") },
            new MonsterSpec { id="M022", name="Frosthorn", species="Ruminante Polar", description="Cervo compacto de cascos largos e galhadas cristalinas.", element="Gelo", biome="Tundra Azul", rarity="Incomum", health=131, attack=19, defense=20, speed=10, experience=76, abilities=new[]{"Investida Glacial", "Galhada Congelante"}, passive="Rastro Nevada", dungeon="Vale Branco", habitat="Tundras", primary=Hex("86BBD8"), secondary=Hex("EAF4F4") },
            new MonsterSpec { id="M023", name="Sylvaro", species="Guardião Arbóreo", description="Entidade alta com tronco oco e cipós musculosos.", element="Natureza", biome="Floresta Primeva", rarity="Rara", health=154, attack=18, defense=23, speed=7, experience=94, abilities=new[]{"Cipó Estrangulante", "Brotação Vigorosa"}, passive="Núcleo Vivo", dungeon="Raiz Ancestral", habitat="Florestas antigas", primary=Hex("3A7D44"), secondary=Hex("95D5B2") },
            new MonsterSpec { id="M024", name="Voltrik", species="Mímico Condutor", description="Criatura hidraico-elétrica que canaliza cargas pelas três caudas.", element="Eletrico", biome="Planalto Condutor", rarity="Rara", health=108, attack=27, defense=13, speed=19, experience=102, abilities=new[]{"Triarca Elétrica", "Surto Capacitivo"}, passive="Carga Ramificada", dungeon="Cúpula Condutora", habitat="Planalto aberto", primary=Hex("4361EE"), secondary=Hex("FDE74C") },
            new MonsterSpec { id="M025", name="Geodrum", species="Colosso Geodo", description="Golem anfíbio de pedras lisas com um núcleo mineral pulsante.", element="Terra", biome="Vale de Cristais", rarity="Épica", health=170, attack=22, defense=27, speed=5, experience=132, abilities=new[]{"Pulso Geodo", "Terremoto Fatiado"}, passive="Núcleo Cristalino", dungeon="Catacumba Mineral", habitat="Vales subterrâneos", primary=Hex("9C6644"), secondary=Hex("76C7C0") },
            new MonsterSpec { id="M026", name="Maridune", species="Raia das Profundezas", description="Raia ampla que navega no ar como uma corrente marinha.", element="Agua", biome="Baía Noturna", rarity="Rara", health=122, attack=21, defense=17, speed=16, experience=97, abilities=new[]{"Ondulação Abissal", "Cauda de Jato"}, passive="Nado Levitante", dungeon="Baía Oculta", habitat="Bacias costeiras", primary=Hex("0077B6"), secondary=Hex("90E0EF") },
            new MonsterSpec { id="M027", name="Umbryx", species="Quimera Sombria", description="Predador quadrúpede com crânio dividido e véu de sombra.", element="Sombrio", biome="Deserto Lunar", rarity="Épica", health=127, attack=29, defense=16, speed=18, experience=136, abilities=new[]{"Mandíbula Eclipsada", "Passo Sem Sombra"}, passive="Ocultação Lunar", dungeon="Cratera Negra", habitat="Desertos noturnos", primary=Hex("261132"), secondary=Hex("C77DFF") },
            new MonsterSpec { id="M028", name="Solara", species="Serafim Mecânico", description="Ave solar com seis asas cristalinas e núcleo dourado.", element="Luz", biome="Pináculo Dourado", rarity="Épica", health=114, attack=30, defense=15, speed=21, experience=140, abilities=new[]{"Hálito Aureolado", "Cortina Prismática"}, passive="Reator Solar", dungeon="Catedral do Amanhecer", habitat="Pináculos", primary=Hex("F4A261"), secondary=Hex("FFF3B0") },
            new MonsterSpec { id="M029", name="Ferrugrim", species="Sentinela de Sucata", description="Sentinela alta de placas articuladas e lança magnética.", element="Metal", biome="Cidade Ferrada", rarity="Rara", health=160, attack=25, defense=26, speed=7, experience=108, abilities=new[]{"Lanceta Magnética", "Paredão Modular"}, passive="Rédeas de Ferrugem", dungeon="Arsenal Vertical", habitat="Cidades abandonadas", primary=Hex("5C677D"), secondary=Hex("E09F3E") },
            new MonsterSpec { id="M030", name="Aetheron", species="Entidade de Fendas", description="Forma bifásica presa a um anel gravitacional rotativo.", element="Arcano", biome="Rift Orbital", rarity="Épica", health=121, attack=31, defense=16, speed=20, experience=145, abilities=new[]{"Fenda Gravítica", "Eco Dimensional"}, passive="Instabilidade Orbital", dungeon="Observatório Rift", habitat="Fissuras dimensionais", primary=Hex("3C096C"), secondary=Hex("48CAE4") }
        };
    }

    private static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString("#" + value, out var color);
        return color;
    }

    private static void GenerateMonster(MonsterSpec spec)
    {
        string folder = MonsterRoot + "/Models/" + spec.id;
        if (!AssetDatabase.IsValidFolder(folder)) CreateFolderPath(MonsterRoot + "/Models", spec.id);

        string materialPath = MonsterRoot + "/Materials/" + spec.id + "_" + spec.name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            material = new Material(shader);
            material.color = spec.primary;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", spec.primary);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.55f);
            AssetDatabase.CreateAsset(material, materialPath);
        }

        var root = new GameObject(spec.id + "_" + spec.name);
        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;

        var body = CreatePrimitive(PrimitiveType.Capsule, "Corpo", root.transform, Vector3.zero, new Vector3(0.54f, 0.70f, 0.42f), material);
        body.transform.localPosition = new Vector3(0f, 0.72f, 0f);
        body.transform.localRotation = Quaternion.identity;

        var head = CreatePrimitive(PrimitiveType.Sphere, "Cabeca", root.transform, new Vector3(0f, 1.38f, 0.08f), new Vector3(0.48f, 0.42f, 0.46f), material);
        var crest = CreateMaterialPart(PrimitiveType.Sphere, "DestaqueFisico", root.transform, new Vector3(0f, 1.72f, 0f), new Vector3(0.28f, 0.16f, 0.28f), spec.secondary);

        for (int i = -1; i <= 1; i += 2)
        {
            var eye = CreatePrimitive(PrimitiveType.Sphere, i < 0 ? "Olho_E" : "Olho_D", root.transform, new Vector3(i * 0.14f, 1.42f, 0.36f), new Vector3(0.08f, 0.08f, 0.05f), null);
            var eyeRenderer = eye.GetComponent<Renderer>();
            eyeRenderer.sharedMaterial = MakeEyeMaterial(spec.id);
        }

        AddDistinctAnatomy(root.transform, spec, material);

        var collider = root.AddComponent<CapsuleCollider>();
        collider.center = new Vector3(0f, 0.82f, 0f);
        collider.radius = 0.48f;
        collider.height = 1.65f;

        var animator = root.AddComponent<MonsterProceduralAnimator>();
        var dataComponent = root.AddComponent<MonsterDataComponent>();

        string dataPath = MonsterRoot + "/Data/" + spec.id + "_" + spec.name + ".asset";
        var data = AssetDatabase.LoadAssetAtPath<MonsterData>(dataPath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<MonsterData>();
            AssetDatabase.CreateAsset(data, dataPath);
        }
        data.monsterId = spec.id;
        data.monsterName = spec.name;
        data.species = spec.species;
        data.description = spec.description;
        data.element = spec.element;
        data.biome = spec.biome;
        data.rarity = spec.rarity;
        data.level = 1;
        data.health = spec.health;
        data.attack = spec.attack;
        data.defense = spec.defense;
        data.speed = spec.speed;
        data.experience = spec.experience;
        data.evolutionStage = 1;
        data.evolutionTarget = "";
        data.abilities = spec.abilities;
        data.passiveAbility = spec.passive;
        data.preferredDungeon = spec.dungeon;
        data.preferredHabitat = spec.habitat;
        data.visualReferences = "Nenhum spritesheet ou imagem 2D confirmado no workspace; design original.";
        EditorUtility.SetDirty(data);
        dataComponent.data = data;

        root.transform.localScale = new Vector3(0.78f, 0.78f, 0.78f);

        string prefabPath = MonsterRoot + "/Prefabs/" + spec.id + "_" + spec.name + ".prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);

        string resourcePath = MonsterRoot + "/Resources/Monsters/" + spec.id + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(root, resourcePath);

        UnityEngine.Object.DestroyImmediate(root);
        EditorUtility.SetDirty(prefab);
    }

    private static Material MakeEyeMaterial(string id)
    {
        string path = MonsterRoot + "/Materials/" + id + "_Olhos.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
        material = new Material(shader) { color = new Color(0.05f, 0.05f, 0.05f) };
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", new Color(0.05f, 0.05f, 0.05f));
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.8f);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void AddDistinctAnatomy(Transform root, MonsterSpec spec, Material material)
    {
        switch (spec.id)
        {
            case "M001":
                CreateMaterialPart(PrimitiveType.Cube, "Chifres", root, new Vector3(-0.32f,1.68f,0.02f), new Vector3(0.12f,0.35f,0.12f), spec.secondary, Quaternion.Euler(0,0,25));
                CreateMaterialPart(PrimitiveType.Cube, "Chifres", root, new Vector3(0.32f,1.68f,0.02f), new Vector3(0.12f,0.35f,0.12f), spec.secondary, Quaternion.Euler(0,0,-25));
                break;
            case "M002":
                CreateMaterialPart(PrimitiveType.Cube, "Placas", root, new Vector3(0,0.82f,-0.43f), new Vector3(0.62f,0.42f,0.12f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Cylinder, "Cauda", root, new Vector3(0,0.42f,-0.50f), new Vector3(0.16f,0.42f,0.16f), spec.secondary, Quaternion.Euler(70,0,0));
                break;
            case "M003":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "Raiz", root, new Vector3(i*0.38f,0.38f,0.08f), new Vector3(0.13f,0.38f,0.13f), spec.secondary, Quaternion.Euler(0,0,i*12));
                break;
            case "M004":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "Antena", root, new Vector3(i*0.22f,1.72f,0.04f), new Vector3(0.055f,0.32f,0.055f), spec.secondary, Quaternion.Euler(0,0,i*18));
                break;
            case "M005":
                CreateMaterialPart(PrimitiveType.Sphere, "EscudoDorsal", root, new Vector3(0,1.02f,-0.18f), new Vector3(0.58f,0.22f,0.58f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "Pata", root, new Vector3(i*0.48f,0.40f,0.05f), new Vector3(0.14f,0.28f,0.14f), spec.secondary);
                break;
            case "M006":
                CreateMaterialPart(PrimitiveType.Sphere, "Barbatana", root, new Vector3(0,1.10f,-0.38f), new Vector3(0.30f,0.46f,0.10f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Capsule, "CaudaAquatica", root, new Vector3(0,0.30f,-0.28f), new Vector3(0.25f,0.42f,0.15f), spec.secondary, Quaternion.Euler(20,0,0));
                break;
            case "M007":
                for (int i=-1;i<=1;i++) CreateMaterialPart(PrimitiveType.Capsule, "EspinhoDorsal", root, new Vector3(i*0.20f,1.25f,-0.35f), new Vector3(0.16f,0.34f,0.16f), spec.secondary, Quaternion.Euler(-55,0,i*8));
                break;
            case "M008":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaCristalina", root, new Vector3(i*0.58f,1.06f,0f), new Vector3(0.18f,0.58f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*28));
                CreateMaterialPart(PrimitiveType.Cylinder, "Halo", root, new Vector3(0,1.80f,0.02f), new Vector3(0.36f,0.04f,0.36f), spec.secondary, Quaternion.Euler(75,0,0));
                break;
            case "M009":
                CreateMaterialPart(PrimitiveType.Cube, "Mandibula", root, new Vector3(0,1.18f,0.38f), new Vector3(0.40f,0.18f,0.22f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "Mandibula", root, new Vector3(i*0.40f,0.72f,0.20f), new Vector3(0.20f,0.28f,0.20f), spec.secondary, Quaternion.Euler(0,0,i*22));
                break;
            case "M010":
                CreateMaterialPart(PrimitiveType.Sphere, "Veo", root, new Vector3(0,1.04f,-0.12f), new Vector3(0.58f,0.72f,0.18f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "BracoEtereo", root, new Vector3(i*0.52f,0.85f,0.05f), new Vector3(0.10f,0.36f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*20));
                break;
            case "M011":
                CreateMaterialPart(PrimitiveType.Capsule, "CaudaDeFogo", root, new Vector3(0,0.72f,-0.58f), new Vector3(0.16f,0.52f,0.16f), spec.secondary, Quaternion.Euler(72,0,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "OrelhaSolar", root, new Vector3(i*0.24f,1.72f,0.02f), new Vector3(0.16f,0.32f,0.16f), spec.secondary, Quaternion.Euler(0,0,i*-18));
                break;
            case "M012":
                CreateMaterialPart(PrimitiveType.Capsule, "NadadeiraDorsal", root, new Vector3(0,1.10f,-0.38f), new Vector3(0.20f,0.48f,0.10f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Cylinder, "EspiralPolar", root, new Vector3(0,0.60f,-0.44f), new Vector3(0.34f,0.34f,0.34f), spec.secondary, Quaternion.Euler(55,0,0));
                break;
            case "M013":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "Patamusgosa", root, new Vector3(i*0.44f,0.34f,0.08f), new Vector3(0.16f,0.36f,0.16f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Sphere, "Cogumelo", root, new Vector3(i*0.30f,1.72f,-0.02f), new Vector3(0.12f,0.12f,0.12f), spec.secondary);
                break;
            case "M014":
                CreateMaterialPart(PrimitiveType.Capsule, "CaudaEletrica", root, new Vector3(0,0.70f,-0.52f), new Vector3(0.12f,0.48f,0.12f), spec.secondary, Quaternion.Euler(62,0,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AntenaFelina", root, new Vector3(i*0.22f,1.70f,0.02f), new Vector3(0.055f,0.30f,0.055f), spec.secondary, Quaternion.Euler(0,0,i*22));
                break;
            case "M015":
                CreateMaterialPart(PrimitiveType.Cube, "CristaRochosa", root, new Vector3(0,1.28f,-0.20f), new Vector3(0.72f,0.34f,0.24f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "CristalDorsal", root, new Vector3(i*0.24f,1.38f,-0.28f), new Vector3(0.12f,0.38f,0.12f), spec.secondary, Quaternion.Euler(8,i*12,0));
                break;
            case "M016":
                for (int i=-1;i<=1;i++) CreateMaterialPart(PrimitiveType.Capsule, "TentaculoCoral", root, new Vector3(i*0.24f,0.48f,0.18f), new Vector3(0.11f,0.42f,0.11f), spec.secondary, Quaternion.Euler(0,0,i*18));
                CreateMaterialPart(PrimitiveType.Sphere, "CorpoCoral", root, new Vector3(0,1.05f,-0.06f), new Vector3(0.58f,0.46f,0.48f), spec.secondary);
                break;
            case "M017":
                for (int i=-1;i<=1;i+=2) {
                    CreateMaterialPart(PrimitiveType.Capsule, "PernaUmbral", root, new Vector3(i*0.48f,0.58f,0.12f), new Vector3(0.10f,0.42f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*32));
                    CreateMaterialPart(PrimitiveType.Capsule, "PernaUmbral", root, new Vector3(i*0.42f,0.58f,-0.26f), new Vector3(0.10f,0.42f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*-32));
                }
                break;
            case "M018":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaCeleste", root, new Vector3(i*0.58f,1.02f,0f), new Vector3(0.16f,0.50f,0.08f), spec.secondary, Quaternion.Euler(0,0,i*30));
                CreateMaterialPart(PrimitiveType.Cylinder, "AnelCeleste", root, new Vector3(0,1.82f,0.02f), new Vector3(0.38f,0.025f,0.38f), spec.secondary, Quaternion.Euler(75,0,0));
                break;
            case "M019":
                for (int i=-1;i<=1;i+=2) {
                    CreateMaterialPart(PrimitiveType.Cube, "PinçaIndustrial", root, new Vector3(i*0.46f,0.78f,0.34f), new Vector3(0.26f,0.12f,0.36f), spec.secondary, Quaternion.Euler(0,0,i*18));
                    CreateMaterialPart(PrimitiveType.Capsule, "PataIndustrial", root, new Vector3(i*0.40f,0.38f,-0.02f), new Vector3(0.14f,0.34f,0.14f), spec.secondary);
                }
                break;
            case "M020":
                CreateMaterialPart(PrimitiveType.Capsule, "MantoAstral", root, new Vector3(0,0.74f,-0.12f), new Vector3(0.52f,0.62f,0.18f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "Orbita", root, new Vector3(i*0.42f,1.38f,0.02f), new Vector3(0.12f,0.025f,0.12f), spec.secondary, Quaternion.Euler(20,i*35,0));
                break;
            case "M021":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "PinçaVulcanica", root, new Vector3(i*0.52f,0.78f,0.30f), new Vector3(0.30f,0.16f,0.38f), spec.secondary, Quaternion.Euler(0,0,i*22));
                CreateMaterialPart(PrimitiveType.Sphere, "NucleoLava", root, new Vector3(0,1.02f,-0.20f), new Vector3(0.38f,0.20f,0.38f), spec.secondary);
                break;
            case "M022":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "GalhadaCristalina", root, new Vector3(i*0.25f,1.78f,0.02f), new Vector3(0.10f,0.38f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*20));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "CascoPolar", root, new Vector3(i*0.42f,0.32f,0.18f), new Vector3(0.18f,0.32f,0.18f), spec.secondary);
                break;
            case "M023":
                CreateMaterialPart(PrimitiveType.Cylinder, "TroncoOco", root, new Vector3(0,1.05f,0), new Vector3(0.58f,0.82f,0.58f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "CipoMusculoso", root, new Vector3(i*0.48f,0.72f,0.10f), new Vector3(0.12f,0.58f,0.12f), spec.secondary, Quaternion.Euler(0,0,i*28));
                break;
            case "M024":
                for (int i=-1;i<=1;i++) CreateMaterialPart(PrimitiveType.Capsule, "CaudaCondutora", root, new Vector3(i*0.24f,0.48f,-0.48f), new Vector3(0.10f,0.46f,0.10f), spec.secondary, Quaternion.Euler(58,i*18,0));
                CreateMaterialPart(PrimitiveType.Cylinder, "CapacitorTriplo", root, new Vector3(0,1.18f,-0.24f), new Vector3(0.36f,0.14f,0.36f), spec.secondary, Quaternion.Euler(70,0,0));
                break;
            case "M025":
                CreateMaterialPart(PrimitiveType.Cube, "GeodoDorsal", root, new Vector3(0,1.18f,-0.16f), new Vector3(0.78f,0.42f,0.34f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PedraPezada", root, new Vector3(i*0.45f,0.34f,0.12f), new Vector3(0.20f,0.38f,0.20f), spec.secondary);
                break;
            case "M026":
                CreateMaterialPart(PrimitiveType.Sphere, "DiscoRaia", root, new Vector3(0,1.00f,-0.04f), new Vector3(0.74f,0.20f,0.58f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Capsule, "CaudaJato", root, new Vector3(0,0.62f,-0.58f), new Vector3(0.10f,0.60f,0.10f), spec.secondary, Quaternion.Euler(68,0,0));
                break;
            case "M027":
                CreateMaterialPart(PrimitiveType.Cube, "CrânioEclipsado", root, new Vector3(0,1.38f,0.18f), new Vector3(0.54f,0.42f,0.32f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PernaUmbral", root, new Vector3(i*0.46f,0.42f,0.10f), new Vector3(0.14f,0.44f,0.14f), spec.secondary, Quaternion.Euler(0,0,i*18));
                break;
            case "M028":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaSerafica", root, new Vector3(i*0.34f,1.12f,-0.02f), new Vector3(0.13f,0.62f,0.08f), spec.secondary, Quaternion.Euler(0,0,i*9));
                CreateMaterialPart(PrimitiveType.Sphere, "ReatorSolar", root, new Vector3(0,1.05f,0.38f), new Vector3(0.24f,0.24f,0.24f), spec.secondary);
                break;
            case "M029":
                CreateMaterialPart(PrimitiveType.Cube, "PlacaSentinela", root, new Vector3(0,1.08f,-0.18f), new Vector3(0.72f,0.54f,0.30f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Capsule, "LancetaMagnetica", root, new Vector3(0.56f,0.82f,0.34f), new Vector3(0.12f,0.58f,0.12f), spec.secondary, Quaternion.Euler(0,0,-28));
                break;
            case "M030":
                CreateMaterialPart(PrimitiveType.Capsule, "NucleoRift", root, new Vector3(0,1.02f,0), new Vector3(0.36f,0.58f,0.36f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Cylinder, "AnelGravitacional", root, new Vector3(0,1.02f,0), new Vector3(0.78f,0.035f,0.78f), spec.secondary, Quaternion.Euler(65,0,18));
                break;
            case "M031":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "PinçaObsidiana", root, new Vector3(i*0.56f,0.78f,0.30f), new Vector3(0.34f,0.16f,0.42f), spec.secondary, Quaternion.Euler(0,0,i*24));
                CreateMaterialPart(PrimitiveType.Sphere, "ConchaMagmatica", root, new Vector3(0,1.02f,-0.20f), new Vector3(0.62f,0.24f,0.50f), spec.secondary);
                break;
            case "M032":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PresaBoreal", root, new Vector3(i*0.16f,1.20f,0.42f), new Vector3(0.09f,0.38f,0.09f), spec.secondary, Quaternion.Euler(20,0,i*-8));
                CreateMaterialPart(PrimitiveType.Capsule, "CaudaNadadeira", root, new Vector3(0,0.42f,-0.52f), new Vector3(0.18f,0.48f,0.18f), spec.secondary, Quaternion.Euler(68,0,0));
                break;
            case "M033":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "EspinhoVivo", root, new Vector3(i*0.19f,1.30f,-0.22f), new Vector3(0.13f,0.34f,0.13f), spec.secondary, Quaternion.Euler(-38,i*8,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "Cascobra", root, new Vector3(i*0.44f,0.34f,0.16f), new Vector3(0.18f,0.34f,0.18f), spec.secondary);
                break;
            case "M034":
                for (int i=-1;i<=1;i+=2) {
                    CreateMaterialPart(PrimitiveType.Capsule, "VentosaCondutora", root, new Vector3(i*0.44f,0.62f,0.18f), new Vector3(0.12f,0.46f,0.12f), spec.secondary, Quaternion.Euler(0,0,i*28));
                    CreateMaterialPart(PrimitiveType.Sphere, "NodoEletrico", root, new Vector3(i*0.38f,1.22f,0.20f), new Vector3(0.14f,0.14f,0.14f), spec.secondary);
                }
                break;
            case "M035":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "GeodoDorsal", root, new Vector3(i*0.28f,1.34f,-0.20f), new Vector3(0.18f,0.42f,0.18f), spec.secondary, Quaternion.Euler(10,i*12,0));
                CreateMaterialPart(PrimitiveType.Cube, "PlacaQuarzítica", root, new Vector3(0,1.04f,-0.30f), new Vector3(0.66f,0.34f,0.28f), spec.secondary);
                break;
            case "M036":
                CreateMaterialPart(PrimitiveType.Capsule, "FocinhoCorrente", root, new Vector3(0,1.10f,0.48f), new Vector3(0.18f,0.38f,0.18f), spec.secondary, Quaternion.Euler(70,0,0));
                CreateMaterialPart(PrimitiveType.Cylinder, "LemeCaudal", root, new Vector3(0,0.58f,-0.58f), new Vector3(0.42f,0.035f,0.42f), spec.secondary, Quaternion.Euler(62,0,0));
                break;
            case "M037":
                CreateMaterialPart(PrimitiveType.Cylinder, "MascaraCoruja", root, new Vector3(0,1.42f,0.28f), new Vector3(0.38f,0.08f,0.38f), spec.secondary, Quaternion.Euler(78,0,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaVespera", root, new Vector3(i*0.58f,1.02f,-0.06f), new Vector3(0.18f,0.56f,0.09f), spec.secondary, Quaternion.Euler(0,0,i*34));
                break;
            case "M038":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "CristaAurora", root, new Vector3(i*0.19f,1.74f,0.02f), new Vector3(0.12f,0.34f,0.12f), spec.secondary, Quaternion.Euler(0,0,i*18));
                CreateMaterialPart(PrimitiveType.Capsule, "CaudaLuminosa", root, new Vector3(0,0.48f,-0.54f), new Vector3(0.12f,0.50f,0.12f), spec.secondary, Quaternion.Euler(66,0,0));
                break;
            case "M039":
                CreateMaterialPart(PrimitiveType.Cylinder, "EngrenagemCentral", root, new Vector3(0,1.02f,-0.22f), new Vector3(0.42f,0.12f,0.42f), spec.secondary, Quaternion.Euler(70,0,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "GarraMecanica", root, new Vector3(i*0.50f,0.56f,0.34f), new Vector3(0.28f,0.12f,0.38f), spec.secondary, Quaternion.Euler(0,0,i*25));
                break;
            case "M040":
                CreateMaterialPart(PrimitiveType.Cube, "CofreDimensional", root, new Vector3(0,1.04f,-0.10f), new Vector3(0.78f,0.72f,0.48f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Cylinder, "ChaveAstral", root, new Vector3(0,1.06f,0.38f), new Vector3(0.14f,0.46f,0.14f), spec.secondary, Quaternion.Euler(90,0,0));
                break;
            case "M041":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "CaudaDeBrasa", root, new Vector3(i*0.28f,0.46f,-0.50f), new Vector3(0.16f,0.48f,0.16f), spec.secondary, Quaternion.Euler(64,i*18,0));
                CreateMaterialPart(PrimitiveType.Capsule, "CristaIncandescente", root, new Vector3(0,1.74f,-0.02f), new Vector3(0.18f,0.40f,0.18f), spec.secondary, Quaternion.Euler(0,0,0));
                break;
            case "M042":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PataNeve", root, new Vector3(i*0.48f,0.34f,0.12f), new Vector3(0.20f,0.38f,0.20f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Cube, "ColeiraGeada", root, new Vector3(0,1.22f,0.20f), new Vector3(0.68f,0.16f,0.30f), spec.secondary);
                break;
            case "M043":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PetalaPredadora", root, new Vector3(i*0.28f,1.18f,0.10f), new Vector3(0.14f,0.48f,0.14f), spec.secondary, Quaternion.Euler(0,0,i*18));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "RaizAmbulante", root, new Vector3(i*0.42f,0.32f,0.16f), new Vector3(0.12f,0.44f,0.12f), spec.secondary, Quaternion.Euler(0,0,i*22));
                break;
            case "M044":
                CreateMaterialPart(PrimitiveType.Cube, "BateriaToracica", root, new Vector3(0,1.04f,0.32f), new Vector3(0.48f,0.30f,0.16f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PataCondutora", root, new Vector3(i*0.46f,0.36f,0.12f), new Vector3(0.14f,0.38f,0.14f), spec.secondary, Quaternion.Euler(0,0,i*12));
                break;
            case "M045":
                CreateMaterialPart(PrimitiveType.Cube, "PlacaBasaltica", root, new Vector3(0,1.08f,-0.18f), new Vector3(0.82f,0.52f,0.38f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "OmoplataBasaltica", root, new Vector3(i*0.48f,0.86f,0.04f), new Vector3(0.30f,0.44f,0.22f), spec.secondary, Quaternion.Euler(0,0,i*18));
                break;
            case "M046":
                CreateMaterialPart(PrimitiveType.Sphere, "CarapacaMarinha", root, new Vector3(0,1.02f,-0.18f), new Vector3(0.74f,0.32f,0.62f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Cylinder, "HeliceTidal", root, new Vector3(0,1.02f,-0.48f), new Vector3(0.48f,0.035f,0.48f), spec.secondary, Quaternion.Euler(68,0,0));
                break;
            case "M047":
                CreateMaterialPart(PrimitiveType.Cube, "MandibulaEclipse", root, new Vector3(0,1.28f,0.38f), new Vector3(0.48f,0.18f,0.34f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "OrelhaLunar", root, new Vector3(i*0.28f,1.72f,0.02f), new Vector3(0.14f,0.34f,0.14f), spec.secondary, Quaternion.Euler(0,0,i*-18));
                break;
            case "M048":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaPrismatica", root, new Vector3(i*0.34f,1.20f,-0.04f), new Vector3(0.10f,0.44f,0.06f), spec.secondary, Quaternion.Euler(0,0,i*14));
                CreateMaterialPart(PrimitiveType.Capsule, "FerrãoCristalino", root, new Vector3(0,0.44f,-0.48f), new Vector3(0.10f,0.38f,0.10f), spec.secondary, Quaternion.Euler(66,0,0));
                break;
            case "M049":
                CreateMaterialPart(PrimitiveType.Sphere, "EscudoAquatico", root, new Vector3(0,1.02f,-0.10f), new Vector3(0.68f,0.42f,0.50f), spec.secondary);
                CreateMaterialPart(PrimitiveType.Cylinder, "HeliceLateral", root, new Vector3(0,0.74f,-0.58f), new Vector3(0.42f,0.032f,0.42f), spec.secondary, Quaternion.Euler(62,0,18));
                break;
            case "M050":
                for (int i=-1;i<=1;i+=2) {
                    CreateMaterialPart(PrimitiveType.Capsule, "PernaDimensional", root, new Vector3(i*0.50f,0.58f,0.12f), new Vector3(0.09f,0.46f,0.09f), spec.secondary, Quaternion.Euler(0,0,i*34));
                    CreateMaterialPart(PrimitiveType.Capsule, "PernaDimensional", root, new Vector3(i*0.44f,0.58f,-0.30f), new Vector3(0.09f,0.46f,0.09f), spec.secondary, Quaternion.Euler(0,0,i*-34));
                }
                CreateMaterialPart(PrimitiveType.Cylinder, "AnelVazio", root, new Vector3(0,1.20f,0), new Vector3(0.52f,0.025f,0.52f), spec.secondary, Quaternion.Euler(65,0,0));
                break;
            case "M051":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "MandibulaMagma", root, new Vector3(i*0.26f,1.16f,0.42f), new Vector3(0.34f,0.16f,0.28f), spec.secondary, Quaternion.Euler(0,0,i*8));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "PlacaMagmatica", root, new Vector3(i*0.27f,1.18f,-0.34f), new Vector3(0.22f,0.20f,0.22f), spec.secondary, Quaternion.Euler(20,i*16,0));
                break;
            case "M052":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "NadadeiraCriogenica", root, new Vector3(i*0.52f,0.78f,0.10f), new Vector3(0.18f,0.44f,0.18f), spec.secondary, Quaternion.Euler(0,0,i*52));
                CreateMaterialPart(PrimitiveType.Capsule, "CristaPolar", root, new Vector3(0,1.38f,-0.38f), new Vector3(0.16f,0.42f,0.16f), spec.secondary, Quaternion.Euler(72,0,0));
                break;
            case "M053":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Sphere, "ChapeuMicelio", root, new Vector3(i*0.22f,1.62f,-0.02f), new Vector3(0.24f,0.12f,0.24f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "RaizMicelio", root, new Vector3(i*0.44f,0.36f,0.12f), new Vector3(0.15f,0.44f,0.15f), spec.secondary, Quaternion.Euler(0,0,i*20));
                break;
            case "M054":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "NucleoColuna", root, new Vector3(i*0.16f,1.28f,-0.22f), new Vector3(0.09f,0.38f,0.09f), spec.secondary, Quaternion.Euler(12,i*10,0));
                CreateMaterialPart(PrimitiveType.Capsule, "CaudaGalvanica", root, new Vector3(0,0.72f,-0.58f), new Vector3(0.12f,0.52f,0.12f), spec.secondary, Quaternion.Euler(68,0,0));
                break;
            case "M055":
                for (int i=-1;i<=1;i+=2) {
                    CreateMaterialPart(PrimitiveType.Capsule, "PinçaMineral", root, new Vector3(i*0.52f,0.64f,0.34f), new Vector3(0.16f,0.38f,0.16f), spec.secondary, Quaternion.Euler(0,0,i*34));
                    CreateMaterialPart(PrimitiveType.Capsule, "PernaMineral", root, new Vector3(i*0.46f,0.30f,-0.14f), new Vector3(0.12f,0.34f,0.12f), spec.secondary);
                }
                CreateMaterialPart(PrimitiveType.Sphere, "GeodoCauda", root, new Vector3(0,1.08f,-0.48f), new Vector3(0.28f,0.28f,0.28f), spec.secondary);
                break;
            case "M056":
                CreateMaterialPart(PrimitiveType.Cylinder, "ConchaNautica", root, new Vector3(0,1.08f,-0.10f), new Vector3(0.48f,0.22f,0.48f), spec.secondary, Quaternion.Euler(90,0,18));
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "TentaculoMisterio", root, new Vector3(i*0.15f,0.52f,0.30f), new Vector3(0.10f,0.42f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*12));
                break;
            case "M057":
                CreateMaterialPart(PrimitiveType.Cube, "MascaraAbissal", root, new Vector3(0,1.48f,0.34f), new Vector3(0.50f,0.34f,0.16f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaLaminar", root, new Vector3(i*0.58f,1.02f,-0.04f), new Vector3(0.16f,0.54f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*38));
                break;
            case "M058":
                CreateMaterialPart(PrimitiveType.Sphere, "EscudoSolar", root, new Vector3(0,1.02f,-0.18f), new Vector3(0.68f,0.26f,0.58f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaHeliada", root, new Vector3(i*0.54f,1.18f,-0.02f), new Vector3(0.12f,0.48f,0.06f), spec.secondary, Quaternion.Euler(0,0,i*26));
                break;
            case "M059":
                CreateMaterialPart(PrimitiveType.Capsule, "CorpoReia", root, new Vector3(0,1.02f,-0.04f), new Vector3(0.68f,0.24f,0.54f), spec.secondary, Quaternion.Euler(70,0,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cylinder, "RodaPistao", root, new Vector3(i*0.58f,0.70f,0.12f), new Vector3(0.30f,0.08f,0.30f), spec.secondary, Quaternion.Euler(0,0,90));
                break;
            case "M060":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "SegmentoVazio", root, new Vector3(i*0.16f,0.92f,-0.14f-i*0.05f), new Vector3(0.15f,0.42f,0.15f), spec.secondary, Quaternion.Euler(0,0,i*12));
                CreateMaterialPart(PrimitiveType.Cylinder, "AnelNulidade", root, new Vector3(0,1.28f,0.02f), new Vector3(0.52f,0.025f,0.52f), spec.secondary, Quaternion.Euler(72,0,0));
                break;
        }
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
        var colliderPart = go.GetComponent<Collider>();
        if (colliderPart != null) UnityEngine.Object.DestroyImmediate(colliderPart);
        return go;
    }

    private static GameObject CreateMaterialPart(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Color color)
    {
        var go = CreatePrimitive(type, name, parent, position, scale, null);
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
        var material = new Material(shader) { color = color };
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private static GameObject CreateMaterialPart(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Color color, Quaternion rotation)
    {
        var go = CreateMaterialPart(type, name, parent, position, scale, color);
        go.transform.localRotation = rotation;
        return go;
    }

    private static void CreateFolderPath(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child)) AssetDatabase.CreateFolder(parent, child);
    }

    private static void WriteCatalog(MonsterSpec[] specs)
    {
        var catalog = new CatalogFile();
        var specLookup = new Dictionary<string, MonsterSpec>();
        foreach (var spec in specs) specLookup[spec.id] = spec;

        for (int i=1;i<=101;i++)
        {
            string id = "M" + i.ToString("D3");
            if (specLookup.TryGetValue(id, out var spec))
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=spec.name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+spec.name+".prefab", data="Assets/Monsters/Data/"+id+"_"+spec.name+".asset", evolutionTarget="" });
            }
            else
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName="", status="pending", prefab="", data="", evolutionTarget="" });
            }
        }
        string json = JsonUtility.ToJson(catalog, true);
        File.WriteAllText(MonsterRoot + "/Data/MonsterCatalog.json", json);
    }

    private static void WriteProgress(MonsterSpec[] specs)
    {
        var progress = new ProgressFile
        {
            referenceStatus = "Nenhum spritesheet, PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE confirmado no workspace. Os M001-M010 sao designs 3D originais.",
            status = "Lote M001-M010 concluido; M011-M101 pendentes.",
            nextPendingId = "M011",
            completedMonsterCreation = false
        };
        progress.currentBatch.AddRange(new[]{ "M001","M002","M003","M004","M005","M006","M007","M008","M009","M010" });
        for (int i=1;i<=101;i++)
        {
            string id="M"+i.ToString("D3");
            if (i<=10) progress.completedIds.Add(id); else progress.pendingIds.Add(id);
        }
        progress.pendingIssues.Add("Confirmar spritesheets/referencias visuais externas antes de definir evolucoes.");
        progress.pendingIssues.Add("Criar lote M011-M020.");
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M001-M010"}, {"status", "completed"}, {"ids", progress.currentBatch },
            {"models", "Hierarquias 3D primitivas com silhuetas distintas"},
            {"prefabs", "Assets/Monsters/Prefabs/M001-M010"},
            {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        string json = JsonUtility.ToJson(progress, true);
        File.WriteAllText(MonsterRoot + "/Data/MonsterCreationProgress.json", json);
    }

    private static void WriteCatalogM031M040(MonsterSpec[] newSpecs)
    {
        var catalog = new CatalogFile { totalPlanned = 101 };
        var lookup = new Dictionary<string, MonsterSpec>();
        foreach (var spec in newSpecs) lookup[spec.id] = spec;

        for (int i = 1; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            if (i <= 10)
            {
                string name = GetM001M010Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (i <= 20)
            {
                string name = GetM011M020Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (i <= 30)
            {
                string name = GetM021M030Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (lookup.TryGetValue(id, out var spec))
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=spec.name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+spec.name+".prefab", data="Assets/Monsters/Data/"+id+"_"+spec.name+".asset", evolutionTarget="" });
            }
            else
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName="", status="pending", prefab="", data="", evolutionTarget="" });
            }
        }
        File.WriteAllText(MonsterRoot + "/Data/MonsterCatalog.json", JsonUtility.ToJson(catalog, true));
    }

    private static void WriteProgressM031M040(MonsterSpec[] specs)
    {
        var progress = new ProgressFile
        {
            totalPlanned = 101,
            nextPendingId = "M041",
            completedMonsterCreation = false,
            referenceStatus = "Nenhum spritesheet, PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE confirmado no workspace. M001-M040 usam designs 3D originais.",
            status = "Lotes M001-M040 concluídos; M041-M101 pendentes."
        };
        for (int i = 1; i <= 40; i++) progress.completedIds.Add("M" + i.ToString("D3"));
        for (int i = 41; i <= 101; i++) progress.pendingIds.Add("M" + i.ToString("D3"));
        progress.currentBatch.AddRange(new[]{ "M031","M032","M033","M034","M035","M036","M037","M038","M039","M040" });
        progress.pendingIssues.Add("Confirmar spritesheets/referencias visuais externas antes de definir evolucoes.");
        progress.pendingIssues.Add("Criar lote M041-M050.");
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M001-M010"}, {"status", "completed"}, {"ids", new[]{ "M001","M002","M003","M004","M005","M006","M007","M008","M009","M010" }}, {"models", "Hierarquias 3D primitivas distintas"}, {"prefabs", "Assets/Monsters/Prefabs/M001-M010"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M011-M020"}, {"status", "completed"}, {"ids", new[]{ "M011","M012","M013","M014","M015","M016","M017","M018","M019","M020" }}, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M011-M020"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M021-M030"}, {"status", "completed"}, {"ids", new[]{ "M021","M022","M023","M024","M025","M026","M027","M028","M029","M030" }}, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M021-M030"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M031-M040"}, {"status", "completed"}, {"ids", progress.currentBatch }, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M031-M040"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        File.WriteAllText(MonsterRoot + "/Data/MonsterCreationProgress.json", JsonUtility.ToJson(progress, true));
    }

    private static void WriteCatalogM051M060(MonsterSpec[] newSpecs)
    {
        var catalog = new CatalogFile { totalPlanned = 101 };
        var lookup = new Dictionary<string, MonsterSpec>();
        foreach (var spec in newSpecs) lookup[spec.id] = spec;

        for (int i = 1; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            if (i <= 10)
            {
                string name = GetM001M010Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (i <= 20)
            {
                string name = GetM011M020Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (i >= 21 && i <= 30)
            {
                string name = GetM021M030Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (lookup.TryGetValue(id, out var spec))
            {
                string prefab = "Assets/Monsters/Prefabs/" + id + "_" + spec.name + ".prefab";
                string data = "Assets/Monsters/Data/" + id + "_" + spec.name + ".asset";
                bool realAssets = AssetDatabase.LoadAssetAtPath<GameObject>(prefab) != null && AssetDatabase.LoadAssetAtPath<MonsterData>(data) != null;
                catalog.monsters.Add(new CatalogEntry
                {
                    monsterId=id,
                    monsterName=spec.name,
                    status=realAssets ? "completed" : "pending",
                    prefab=realAssets ? prefab : "",
                    data=realAssets ? data : "",
                    evolutionTarget=""
                });
            }
            else
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName="", status="pending", prefab="", data="", evolutionTarget="" });
            }
        }
        File.WriteAllText(MonsterRoot + "/Data/MonsterCatalog.json", JsonUtility.ToJson(catalog, true));
    }

    private static void WriteProgressM051M060(MonsterSpec[] specs)
    {
        var progress = new ProgressFile
        {
            totalPlanned = 101,
            nextPendingId = "M031",
            completedMonsterCreation = false,
            referenceStatus = "Nenhum spritesheet, PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE confirmado no workspace. M001-M030 e M051-M060 usam designs 3D originais.",
            status = "Lotes M001-M030 concluídos; M031-M050 e M061-M101 pendentes; M051-M060 disponíveis após geração real."
        };

        for (int i = 1; i <= 30; i++) progress.completedIds.Add("M" + i.ToString("D3"));
        var generatedIds = new List<string>();
        foreach (var spec in specs)
        {
            string prefab = "Assets/Monsters/Prefabs/" + spec.id + "_" + spec.name + ".prefab";
            string data = "Assets/Monsters/Data/" + spec.id + "_" + spec.name + ".asset";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefab) != null && AssetDatabase.LoadAssetAtPath<MonsterData>(data) != null)
            {
                progress.completedIds.Add(spec.id);
                generatedIds.Add(spec.id);
            }
        }

        for (int i = 31; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            if (i >= 51 && i <= 60) continue;
            progress.pendingIds.Add(id);
        }

        progress.currentBatch.AddRange(generatedIds);
        progress.pendingIssues.Add("Confirmar spritesheets/referencias visuais externas antes de definir evolucoes.");
        progress.pendingIssues.Add("Gerar os assets reais pendentes de M031-M050.");
        progress.pendingIssues.Add("Criar lote M061-M070.");

        progress.batches.Add(new Dictionary<string, object> { {"batch", "M001-M010"}, {"status", "completed"}, {"ids", new[]{ "M001","M002","M003","M004","M005","M006","M007","M008","M009","M010" }}, {"models", "Hierarquias 3D primitivas distintas"}, {"prefabs", "Assets/Monsters/Prefabs/M001-M010"}, {"evolutions", "Nenhuma definida; referencias insuficientes"} });
        progress.batches.Add(new Dictionary<string, object> { {"batch", "M011-M020"}, {"status", "completed"}, {"ids", new[]{ "M011","M012","M013","M014","M015","M016","M017","M018","M019","M020" }}, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M011-M020"}, {"evolutions", "Nenhuma definida; referencias insuficientes"} });
        progress.batches.Add(new Dictionary<string, object> { {"batch", "M021-M030"}, {"status", "completed"}, {"ids", new[]{ "M021","M022","M023","M024","M025","M026","M027","M028","M029","M030" }}, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M021-M030"}, {"evolutions", "Nenhuma definida; referencias insuficientes"} });
        progress.batches.Add(new Dictionary<string, object> { {"batch", "M031-M040"}, {"status", "pending"}, {"ids", new[]{ "M031","M032","M033","M034","M035","M036","M037","M038","M039","M040" }}, {"models", "Especificacoes no gerador; prefabs e dados ainda inexistentes"}, {"prefabs", "Pendente"}, {"evolutions", "Nenhuma definida; referencias insuficientes"} });
        progress.batches.Add(new Dictionary<string, object> { {"batch", "M041-M050"}, {"status", "pending"}, {"ids", new[]{ "M041","M042","M043","M044","M045","M046","M047","M048","M049","M050" }}, {"models", "Especificacoes no gerador; prefabs e dados ainda inexistentes"}, {"prefabs", "Pendente"}, {"evolutions", "Nenhuma definida; referencias insuficientes"} });
        progress.batches.Add(new Dictionary<string, object> { {"batch", "M051-M060"}, {"status", generatedIds.Count == 10 ? "completed" : "pending"}, {"ids", generatedIds.Count == 10 ? generatedIds : new List<string>()}, {"models", "Hierarquias 3D distintas com silhuetas, colliders e pivot VR"}, {"prefabs", "Assets/Monsters/Prefabs/M051-M060"}, {"evolutions", "Nenhuma definida; referencias insuficientes"} });

        File.WriteAllText(MonsterRoot + "/Data/MonsterCreationProgress.json", JsonUtility.ToJson(progress, true));
    }

    private static void WriteCatalogM041M050(MonsterSpec[] newSpecs)
    {
        var catalog = new CatalogFile { totalPlanned = 101 };
        var lookup = new Dictionary<string, MonsterSpec>();
        foreach (var spec in newSpecs) lookup[spec.id] = spec;

        for (int i = 1; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            if (i <= 10)
            {
                string name = GetM001M010Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (i <= 20)
            {
                string name = GetM011M020Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (i <= 30)
            {
                string name = GetM021M030Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+name+".prefab", data="Assets/Monsters/Data/"+id+"_"+name+".asset", evolutionTarget="" });
            }
            else if (i >= 31 && i <= 40)
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName="", status="pending", prefab="", data="", evolutionTarget="" });
            }
            else if (lookup.TryGetValue(id, out var spec))
            {
                string prefab = "Assets/Monsters/Prefabs/" + id + "_" + spec.name + ".prefab";
                string data = "Assets/Monsters/Data/" + id + "_" + spec.name + ".asset";
                bool realAssets = AssetDatabase.LoadAssetAtPath<GameObject>(prefab) != null && AssetDatabase.LoadAssetAtPath<MonsterData>(data) != null;
                catalog.monsters.Add(new CatalogEntry
                {
                    monsterId=id,
                    monsterName=spec.name,
                    status=realAssets ? "completed" : "pending",
                    prefab=realAssets ? prefab : "",
                    data=realAssets ? data : "",
                    evolutionTarget=""
                });
            }
            else
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName="", status="pending", prefab="", data="", evolutionTarget="" });
            }
        }
        File.WriteAllText(MonsterRoot + "/Data/MonsterCatalog.json", JsonUtility.ToJson(catalog, true));
    }

    private static void WriteProgressM041M050(MonsterSpec[] specs)
    {
        var progress = new ProgressFile
        {
            totalPlanned = 101,
            nextPendingId = "M031",
            completedMonsterCreation = false,
            referenceStatus = "Nenhum spritesheet, PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE confirmado no workspace. M001-M030 e M041-M050 usam designs 3D originais.",
            status = "Lotes M001-M030 e M041-M050 concluídos; M031-M040 e M051-M101 pendentes."
        };

        for (int i = 1; i <= 30; i++) progress.completedIds.Add("M" + i.ToString("D3"));
        var generatedIds = new List<string>();
        foreach (var spec in specs)
        {
            string prefab = "Assets/Monsters/Prefabs/" + spec.id + "_" + spec.name + ".prefab";
            string data = "Assets/Monsters/Data/" + spec.id + "_" + spec.name + ".asset";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefab) != null && AssetDatabase.LoadAssetAtPath<MonsterData>(data) != null)
            {
                progress.completedIds.Add(spec.id);
                generatedIds.Add(spec.id);
            }
        }

        for (int i = 31; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            if (i >= 41 && i <= 50) continue;
            progress.pendingIds.Add(id);
        }

        progress.currentBatch.AddRange(generatedIds);
        progress.pendingIssues.Add("Confirmar spritesheets/referencias visuais externas antes de definir evolucoes.");
        progress.pendingIssues.Add("Criar lote M051-M060.");
        progress.pendingIssues.Add("Gerar os assets reais pendentes de M031-M040.");

        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M001-M010"}, {"status", "completed"}, {"ids", new[]{ "M001","M002","M003","M004","M005","M006","M007","M008","M009","M010" }}, {"models", "Hierarquias 3D primitivas distintas"}, {"prefabs", "Assets/Monsters/Prefabs/M001-M010"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M011-M020"}, {"status", "completed"}, {"ids", new[]{ "M011","M012","M013","M014","M015","M016","M017","M018","M019","M020" }}, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M011-M020"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M021-M030"}, {"status", "completed"}, {"ids", new[]{ "M021","M022","M023","M024","M025","M026","M027","M028","M029","M030" }}, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M021-M030"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M031-M040"}, {"status", "pending"}, {"ids", new[]{ "M031","M032","M033","M034","M035","M036","M037","M038","M039","M040" }}, {"models", "Especificacoes no gerador; prefabs e dados ainda inexistentes"}, {"prefabs", "Pendente"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M041-M050"}, {"status", generatedIds.Count == 10 ? "completed" : "pending"}, {"ids", generatedIds.Count == 10 ? generatedIds : new List<string>() }, {"models", "Hierarquias 3D distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M041-M050"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });

        File.WriteAllText(MonsterRoot + "/Data/MonsterCreationProgress.json", JsonUtility.ToJson(progress, true));
    }

    private static string GetM021M030Name(string id)
    {
        switch (id)
        {
            case "M021": return "Cindrak";
            case "M022": return "Frosthorn";
            case "M023": return "Sylvaro";
            case "M024": return "Voltrik";
            case "M025": return "Geodrum";
            case "M026": return "Maridune";
            case "M027": return "Umbryx";
            case "M028": return "Solara";
            case "M029": return "Ferrugrim";
            case "M030": return "Aetheron";
            default: return "";
        }
    }

    private static void WriteCatalogM021M030(MonsterSpec[] newSpecs)
    {
        var catalog = new CatalogFile { totalPlanned = 101 };
        var lookup = new Dictionary<string, MonsterSpec>();
        foreach (var spec in newSpecs) lookup[spec.id] = spec;

        for (int i = 1; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            if (i <= 10) catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=GetM001M010Name(id), status="data_prepared", prefab="", data="Assets/Monsters/Data/"+id+"_"+GetM001M010Name(id)+".json", evolutionTarget="" });
            else if (i <= 20)
            {
                string name = GetM011M020Name(id);
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=name, status="data_prepared", prefab="", data="Assets/Monsters/Data/"+id+"_"+name+".json", evolutionTarget="" });
            }
            else if (lookup.TryGetValue(id, out var spec)) catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=spec.name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+spec.name+".prefab", data="Assets/Monsters/Data/"+id+"_"+spec.name+".asset", evolutionTarget="" });
            else catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName="", status="pending", prefab="", data="", evolutionTarget="" });
        }
        File.WriteAllText(MonsterRoot + "/Data/MonsterCatalog.json", JsonUtility.ToJson(catalog, true));
    }

    private static string GetM011M020Name(string id)
    {
        switch (id)
        {
            case "M011": return "Solnix";
            case "M012": return "Glacivex";
            case "M013": return "Mossgrim";
            case "M014": return "Kairo";
            case "M015": return "Terragon";
            case "M016": return "Corallin";
            case "M017": return "Noxara";
            case "M018": return "Luxwing";
            case "M019": return "Ferrovul";
            case "M020": return "Astralyn";
            default: return "";
        }
    }

    private static void WriteProgressM021M030(MonsterSpec[] specs)
    {
        var progress = new ProgressFile
        {
            totalPlanned = 101,
            nextPendingId = "M031",
            completedMonsterCreation = false,
            referenceStatus = "Nenhum spritesheet, PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE confirmado no workspace. M001-M030 usam designs 3D originais.",
            status = "Lotes M001-M030 concluídos; M031-M101 pendentes."
        };
        for (int i = 1; i <= 30; i++) progress.completedIds.Add("M" + i.ToString("D3"));
        for (int i = 31; i <= 101; i++) progress.pendingIds.Add("M" + i.ToString("D3"));
        progress.currentBatch.AddRange(new[]{ "M021","M022","M023","M024","M025","M026","M027","M028","M029","M030" });
        progress.pendingIssues.Add("Confirmar spritesheets/referencias visuais externas antes de definir evolucoes.");
        progress.pendingIssues.Add("Criar lote M031-M040.");
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M001-M010"}, {"status", "completed"}, {"ids", new[]{ "M001","M002","M003","M004","M005","M006","M007","M008","M009","M010" }}, {"models", "Hierarquias 3D primitivas distintas"}, {"prefabs", "Assets/Monsters/Prefabs/M001-M010"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M011-M020"}, {"status", "data_prepared"}, {"ids", new[]{ "M011","M012","M013","M014","M015","M016","M017","M018","M019","M020" }}, {"models", "Hierarquias 3D preparadas no gerador"}, {"prefabs", "Pendente de verificação de assets reais"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M021-M030"}, {"status", "completed"}, {"ids", progress.currentBatch }, {"models", "Hierarquias 3D primitivas distintas com colliders e pivots VR"}, {"prefabs", "Assets/Monsters/Prefabs/M021-M030"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        File.WriteAllText(MonsterRoot + "/Data/MonsterCreationProgress.json", JsonUtility.ToJson(progress, true));
    }

    private static void WriteCatalogM011M020(MonsterSpec[] newSpecs)
    {
        var catalog = new CatalogFile { totalPlanned = 101 };
        var lookup = new Dictionary<string, MonsterSpec>();
        foreach (var spec in newSpecs) lookup[spec.id] = spec;

        for (int i = 1; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            if (i <= 10)
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=GetM001M010Name(id), status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+GetM001M010Name(id)+".prefab", data="Assets/Monsters/Data/"+id+"_"+GetM001M010Name(id)+".asset", evolutionTarget="" });
            }
            else if (lookup.TryGetValue(id, out var spec))
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName=spec.name, status="completed", prefab="Assets/Monsters/Prefabs/"+id+"_"+spec.name+".prefab", data="Assets/Monsters/Data/"+id+"_"+spec.name+".asset", evolutionTarget="" });
            }
            else
            {
                catalog.monsters.Add(new CatalogEntry { monsterId=id, monsterName="", status="pending", prefab="", data="", evolutionTarget="" });
            }
        }
        File.WriteAllText(MonsterRoot + "/Data/MonsterCatalog.json", JsonUtility.ToJson(catalog, true));
    }

    private static string GetM001M010Name(string id)
    {
        switch (id)
        {
            case "M001": return "Brumar";
            case "M002": return "Pyrrik";
            case "M003": return "Folhurno";
            case "M004": return "Voltaris";
            case "M005": return "Arenox";
            case "M006": return "Nymora";
            case "M007": return "Cravel";
            case "M008": return "Celestia";
            case "M009": return "Mordrill";
            case "M010": return "Sopor";
            default: return "";
        }
    }

    private static void WriteProgressM011M020(MonsterSpec[] specs)
    {
        var progress = new ProgressFile
        {
            totalPlanned = 101,
            nextPendingId = "M021",
            completedMonsterCreation = false,
            referenceStatus = "Nenhum spritesheet, PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE confirmado no workspace. M001-M020 usam designs 3D originais.",
            status = "Lotes M001-M010 e M011-M020 concluidos; M021-M101 pendentes."
        };

        for (int i = 1; i <= 20; i++) progress.completedIds.Add("M" + i.ToString("D3"));
        for (int i = 21; i <= 101; i++) progress.pendingIds.Add("M" + i.ToString("D3"));
        progress.currentBatch.AddRange(new[]{ "M011","M012","M013","M014","M015","M016","M017","M018","M019","M020" });
        progress.pendingIssues.Add("Confirmar spritesheets/referencias visuais externas antes de definir evolucoes.");
        progress.pendingIssues.Add("Criar lote M021-M030.");
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M001-M010"}, {"status", "completed"}, {"ids", new[]{ "M001","M002","M003","M004","M005","M006","M007","M008","M009","M010" }}, {"models", "Hierarquias 3D primitivas com silhuetas distintas"}, {"prefabs", "Assets/Monsters/Prefabs/M001-M010"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        progress.batches.Add(new Dictionary<string, object> {
            {"batch", "M011-M020"}, {"status", "completed"}, {"ids", progress.currentBatch }, {"models", "Hierarquias 3D primitivas distintas com pivots centralizados"}, {"prefabs", "Assets/Monsters/Prefabs/M011-M020"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
        });
        File.WriteAllText(MonsterRoot + "/Data/MonsterCreationProgress.json", JsonUtility.ToJson(progress, true));
    }
}
#endif
