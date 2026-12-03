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

    [MenuItem("MAXSMORRRA/Gerar Monstros M091-M101")]
    public static void GenerateBatchM091M101()
    {
        GenerateBatchRange(BuildSpecsM091M101(), 91, 101, "M091-M101", false);
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M081-M090")]
    public static void GenerateBatchM081M090()
    {
        GenerateBatchRange(BuildSpecsM081M090(), 81, 90, "M081-M090", false);
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M071-M080")]
    public static void GenerateBatchM071M080()
    {
        GenerateBatchRange(BuildSpecsM071M080(), 71, 80, "M071-M080", false);
    }

    [MenuItem("MAXSMORRRA/Gerar Monstros M061-M070")]
    public static void GenerateBatchM061M070()
    {
        GenerateBatchRange(BuildSpecsM061M070(), 61, 70, "M061-M070", true);
    }

    private static void GenerateBatchRange(MonsterSpec[] specs, int firstId, int lastId, string batchName, bool markFullyCreated)
    {
        EnsureFolders();
        foreach (var spec in specs) GenerateMonster(spec);
        WriteCatalogM061M101(specs, firstId, lastId);
        WriteProgressM061M101(specs, firstId, lastId, batchName, markFullyCreated);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MAXSMORRRA] " + batchName + " gerado: " + specs.Length + " modelos 3D distintos, prefabs, materiais, dados, colliders e animacao procedural.");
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

    private static MonsterSpec[] BuildSpecsM061M070()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M061", name="Ashmantis", species="Louva-a-lava", description="Predador vigilante com lâminas de cinza presa às patas.", element="Fogo", biome="Campos Incandescentes", rarity="Rara", health=164, attack=31, defense=22, speed=16, experience=188, abilities=new[]{"Lâmina de Cinza","Salto da Fornalha"}, passive="Calor Persistente", dungeon="Fornalha Oca", habitat="Campos vulcânicos", primary=Hex("712D1B"), secondary=Hex("FF7A00") },
            new MonsterSpec { id="M062", name="Permafawn", species="Cervo Criostático", description="Cervo juvenil com galhos encapsulados em cristais permanentes.", element="Gelo", biome="Tundra da Aurora", rarity="Rara", health=157, attack=24, defense=25, speed=18, experience=184, abilities=new[]{"Galho Esfria","Galope de Gelo"}, passive="Passos Nevados", dungeon="Vale Branco", habitat="Tundra polar", primary=Hex("75A9C8"), secondary=Hex("EAFBFF") },
            new MonsterSpec { id="M063", name="Sporestag", species="Cervo Micelial", description="Quadrúpede coberto por esporos que amadurecem em ritmos próprios.", element="Natureza", biome="Cárcere Verde", rarity="Épica", health=181, attack=25, defense=29, speed=13, experience=205, abilities=new[]{"Gálea de Esporos","Passo Germinal"}, passive="Rede Viva", dungeon="Jardim Subterrâneo", habitat="Floresta micelial", primary=Hex("397A50"), secondary=Hex("B5E48C") },
            new MonsterSpec { id="M064", name="Ionmoth", species="Mariposa Iônica", description="Inseto noturno cujas asas armazenam carga em padrões visíveis.", element="Eletrico", biome="Falha Tempestuosa", rarity="Rara", health=142, attack=33, defense=17, speed=26, experience=196, abilities=new[]{"Alas Condutoras","Pulso Iônico"}, passive="Carga Noturna", dungeon="Ninho Atmosférico", habitat="Penhascos elétricos", primary=Hex("284B63"), secondary=Hex("FFE66D") },
            new MonsterSpec { id="M065", name="Obsidrill", species="Broca Obsidiana", description="Escavador cilíndrico com broca central e patas de rocha negra.", element="Terra", biome="Abismo Mineral", rarity="Rara", health=174, attack=28, defense=31, speed=9, experience=190, abilities=new[]{"Broca Sísmica","Escudo Lítico"}, passive="Perfuração Estável", dungeon="Galeria Negra", habitat="Minas profundas", primary=Hex("302B2A"), secondary=Hex("A5A58D") },
            new MonsterSpec { id="M066", name="Brineeel", species="Enguia Salina", description="Enguia alongada com nós elétricos naturais e escamas transparentes.", element="Agua", biome="Estreito Salino", rarity="Rara", health=155, attack=30, defense=20, speed=27, experience=198, abilities=new[]{"Nó Salino","Encaracolada Oceânica"}, passive="Membrana Salina", dungeon="Estreito Silencioso", habitat="Canal oceânico", primary=Hex("176B87"), secondary=Hex("78D5E3") },
            new MonsterSpec { id="M067", name="Gloombat", species="Morcego Penumbroso", description="Morçe gO compacto com membranas divididas em mapas de sombras.", element="Sombrio", biome="Gruta Eclipse", rarity="Épica", health=148, attack=35, defense=18, speed=29, experience=218, abilities=new[]{"Eco Eclipse","Dobra de Asas"}, passive="Eco Silencioso", dungeon="Gruta sem Eco", habitat="Cavernas lunares", primary=Hex("241B2F"), secondary=Hex("9D79BC") },
            new MonsterSpec { id="M068", name="Aurelleaf", species="Folha Solar", description="Inseto vegetal que abre seis placas solares ao se alimentar de luz.", element="Luz", biome="Jardim do Sol", rarity="Rara", health=151, attack=29, defense=21, speed=25, experience=192, abilities=new[]{"Folha Fotônica","Dispersão Solar"}, passive="Fotosíntese Cura", dungeon="Serra Dourada", habitat="Campos iluminados", primary=Hex("9C6B30"), secondary=Hex("FFE45E") },
            new MonsterSpec { id="M069", name="Tinkerclaw", species="Caranguejo Automatizado", description="Crustáceo mecânico com pinças intercambiáveis e olhos de sensor.", element="Metal", biome="Porto Mecânico", rarity="Rara", health=169, attack=30, defense=28, speed=14, experience=200, abilities=new[]{"Pinça Intercambiável","Bloqueio Mecânico"}, passive="Manutenção Ativa", dungeon="Oficina da Maré", habitat="Portos industriais", primary=Hex("536878"), secondary=Hex("F4D35E") },
            new MonsterSpec { id="M070", name="Mirrormage", species="Feiticeiro Reflexivo", description="Entidade prismática que multiplica sua silhueta em planos distantes.", element="Arcano", biome="Salão dos Espelhos", rarity="Épica", health=159, attack=38, defense=19, speed=24, experience=224, abilities=new[]{"Reflexo Rift","Espelho Fugaz"}, passive="Pluralidade", dungeon="Galeria Infinita", habitat="Planos reflexivos", primary=Hex("372772"), secondary=Hex("62DDF5") }
        };
    }

    private static MonsterSpec[] BuildSpecsM071M080()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M071", name="Cinderhorn", species="Rinoceronte de Cinza", description="Baluarte quadrúpede com chifre oco que expele vapor negro.", element="Fogo", biome="Cratera Cinzenta", rarity="Épica", health=194, attack=34, defense=32, speed=11, experience=228, abilities=new[]{"Chifre Calcinado","Muro de Cinza"}, passive="Casca Térmica", dungeon="Cratera Adormecida", habitat="Erupções antigas", primary=Hex("5F3427"), secondary=Hex("E06C38") },
            new MonsterSpec { id="M072", name="Polaris", species="Raposa Polar", description="Raposa de três caudas coberta por constelações geladas.", element="Gelo", biome="Aurora Polar", rarity="Rara", health=153, attack=29, defense=20, speed=28, experience=206, abilities=new[]{"Três Caudas","Nevasca Estelar"}, passive="Rastro Boreal", dungeon="Cúpula Polar", habitat="Campos glaciais", primary=Hex("559CAD"), secondary=Hex("D9EDF7") },
            new MonsterSpec { id="M073", name="Rootwatch", species="Sentinela Enraizada", description="Totem vivo que anda sobre raízes largas e observa em quatro faces.", element="Natureza", biome="Bosque dos Totens", rarity="Épica", health=202, attack=27, defense=34, speed=8, experience=232, abilities=new[]{"Quatro Faces","Raiz Sentinela"}, passive="Terreno Próspero", dungeon="Bosque Escrito", habitat="Florestas antigas", primary=Hex("4D6A50"), secondary=Hex("9AE66E") },
            new MonsterSpec { id="M074", name="Thunderkelp", species="Alga Tempestuosa", description="Colônia aquática que conduz raios entre lâminas flutuantes.", element="Eletrico", biome="Mar de Trovoadas", rarity="Rara", health=167, attack=32, defense=24, speed=20, experience=210, abilities=new[]{"Rede Condutora","Maré Elétrica"}, passive="Amarra Elétrica", dungeon="Baía Trovejante", habitat="Oceanos tempestuosos", primary=Hex("315B7D"), secondary=Hex("FDE74C") },
            new MonsterSpec { id="M075", name="Pebblord", species="Monarca Seixo", description="Pequeno soberano de pedras empilhadas que muda de centro ao andar.", element="Terra", biome="Colina dos Seixos", rarity="Incomum", health=178, attack=25, defense=30, speed=12, experience=201, abilities=new[]{"Coroa Pétrea","Rolamento Régio"}, passive="Centro de Massa", dungeon="Trono da Colina", habitat="Campos rochosos", primary=Hex("7A6C5D"), secondary=Hex("CAB69B") },
            new MonsterSpec { id="M076", name="Leviathanet", species="Pequeno Leviatã", description="Ser marítimo compacto com três barbatanas de rede e boca luminosa.", element="Agua", biome="Abismo Azul", rarity="Épica", health=198, attack=36, defense=27, speed=17, experience=238, abilities=new[]{"Rede Profunda","Rugido da Fossa"}, passive="Pressão Abissal", dungeon="Fossa Azul", habitat="Abismo oceânico", primary=Hex("164E70"), secondary=Hex("5BC0EB") },
            new MonsterSpec { id="M077", name="Shadehusk", species="Casca Sombria", description="Inseto vazado cuja carapaça recolhe silhuetas passageiras.", element="Sombrio", biome="Fábrica Noturna", rarity="Rara", health=170, attack=34, defense=26, speed=22, experience=214, abilities=new[]{"Casca Colecionadora","Corte Silencioso"}, passive="Silhueta Rouba", dungeon="Usina da Noite", habitat="Zonas industriais", primary=Hex("30233A"), secondary=Hex("B388EB") },
            new MonsterSpec { id="M078", name="Lanternwing", species="Cigarra Radiante", description="Cigarra alta com lanternas anexadas às asas e pulso musical.", element="Luz", biome="Vale das Lanternas", rarity="Rara", health=162, attack=31, defense=23, speed=24, experience=212, abilities=new[]{"Canto Luminoso","Lanterna Espiral"}, passive="Pulso Harmônico", dungeon="Vale Sonoro", habitat="Vales iluminados", primary=Hex("D2A24C"), secondary=Hex("FFF1A8") },
            new MonsterSpec { id="M079", name="Alloyant", species="Formiga Liga", description="Formiga gigante feita de liga modular com antenas de sensor.", element="Metal", biome="Ninho Industrial", rarity="Rara", health=185, attack=33, defense=33, speed=16, experience=220, abilities=new[]{"Mandíbula Liga","Coluna Modular"}, passive="Liga Reativa", dungeon="Colônia Férrea", habitat="Subsolos industriais", primary=Hex("59636A"), secondary=Hex("C8BFC7") },
            new MonsterSpec { id="M080", name="Oracube", species="Cubo Oracular", description="Artefato cúbico suspenso que revela caminhos em seis faces móveis.", element="Arcano", biome="Biblioteca Rift", rarity="Épica", health=176, attack=39, defense=24, speed=21, experience=244, abilities=new[]{"Profecia Cúbica","Face Alternada"}, passive="Seis Respostas", dungeon="Biblioteca Sem Saída", habitat="Arquivos rift", primary=Hex("251A55"), secondary=Hex("72EFDD") }
        };
    }

    private static MonsterSpec[] BuildSpecsM081M090()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M081", name="Lavacrab", species="Caranguejo de Caldeira", description="Crustáceo lento com concha aquecida e quatro pinças em oposição.", element="Fogo", biome="Caldeira Azul", rarity="Épica", health=205, attack=36, defense=35, speed=10, experience=250, abilities=new[]{"Pinça Caldeira","Maré de Brasa"}, passive="Concha Quente", dungeon="Núcleo Azul", habitat="Caldeiras minerais", primary=Hex("7A2E2E"), secondary=Hex("FF9F1C") },
            new MonsterSpec { id="M082", name="Snowmantle", species="Mamute Nevado", description="Mamute compacto protegido por mantos que guardam calor interno.", element="Gelo", biome="Estepes Brancas", rarity="Épica", health=214, attack=30, defense=37, speed=9, experience=256, abilities=new[]{"Manto Nevada","Gelo de Marfim"}, passive="Núcleo Térmico", dungeon="Estepa Congelada", habitat="Estepes polares", primary=Hex("6B8E9E"), secondary=Hex("E7F4F8") },
            new MonsterSpec { id="M083", name="Vinewyrm", species="Serpente Cipoidal", description="Serpente formada por cipós grossos com fruto defensivo na nuca.", element="Natureza", biome="Mangue Vivo", rarity="Rara", health=190, attack=32, defense=29, speed=19, experience=242, abilities=new[]{"Nó Cipó","Fruto Defensor"}, passive="Brota ao Mover", dungeon="Mangue Entrelaçado", habitat="Manguezais antigos", primary=Hex("365C46"), secondary=Hex("A7D46F") },
            new MonsterSpec { id="M084", name="Staticjack", species="Coelho Estático", description="Pequeno corredor com orelhas metálicas que acumulam cargas sucessivas.", element="Eletrico", biome="Campo Condutor", rarity="Rara", health=174, attack=37, defense=21, speed=31, experience=248, abilities=new[]{"Galope Volt","Orelha Rastreadora"}, passive="Carga em Sequência", dungeon="Campo de Antenas", habitat="Pradarias elétricas", primary=Hex("355070"), secondary=Hex("FFD166") },
            new MonsterSpec { id="M085", name="Crystalisk", species="Lagarto Cristalino", description="Lagarto serrilhado com espinha dorsal formada por cristais dobráveis.", element="Terra", biome="Caverna Prisma", rarity="Épica", health=201, attack=34, defense=36, speed=15, experience=260, abilities=new[]{"Espinha Prisma","Refração Petrificada"}, passive="Cristal Reativo", dungeon="Caverna Prisma", habitat="Cristais profundos", primary=Hex("6D597A"), secondary=Hex("BFD7EA") },
            new MonsterSpec { id="M086", name="Tidehound", species="Cão das Marés", description="Cão aquático cuja juba forma curvas contínuas como uma correnteza.", element="Agua", biome="Ilhas Rotatórias", rarity="Rara", health=193, attack=35, defense=28, speed=26, experience=246, abilities=new[]{"Juba de Corrente","Investida Ebb"}, passive="Nado Reverso", dungeon="Ilha Giratória", habitat="Arquipélagos", primary=Hex("1D6A84"), secondary=Hex("83C5BE") },
            new MonsterSpec { id="M087", name="Nightweaver", species="Tecelão Noturno", description="Aracnídeo alto que tece fios escuros em padrões de destino.", element="Sombrio", biome="Câmara das Sombras", rarity="Épica", health=187, attack=40, defense=25, speed=27, experience=268, abilities=new[]{"Teia Fatal","Nós de Penumbra"}, passive="Destino Escuro", dungeon="Câmara da Linha", habitat="Ravinas lunares", primary=Hex("291C36"), secondary=Hex("C77DFF") },
            new MonsterSpec { id="M088", name="Dawndeer", species="Cervo da Aurora", description="Cervo gracioso com galhos de luz que crescem ao nascer do dia.", element="Luz", biome="Campo do Amanhecer", rarity="Rara", health=181, attack=36, defense=26, speed=30, experience=252, abilities=new[]{"Galope Aurora","Galhos Radiantes"}, passive="Primeira Luz", dungeon="Portal do Leste", habitat="Campos altos", primary=Hex("D6A84B"), secondary=Hex("FFF3B0") },
            new MonsterSpec { id="M089", name="Ironmammoth", species="Mamute Mecânico", description="Mamute blindado com pistões nas pernas e presas de aço oco.", element="Metal", biome="Savana de Sucata", rarity="Épica", health=218, attack=38, defense=39, speed=12, experience=264, abilities=new[]{"Investida Pistão","Presa Magnética"}, passive="Blindagem Modular", dungeon="Fábrica da Savana", habitat="Ruínas industriais", primary=Hex("4A4E69"), secondary=Hex("F4D35E") },
            new MonsterSpec { id="M090", name="Dreamneedle", species="Espinho Onírico", description="Criatura de agulha flutuante que costura pequenas fissuras reais.", element="Arcano", biome="Ateliê do Sonho", rarity="Épica", health=184, attack=41, defense=27, speed=28, experience=272, abilities=new[]{"Ponto Dimensional","Fio Onírico"}, passive="Costura do Sono", dungeon="Ateliê Sem Tempo", habitat="Sonhos limítrofes", primary=Hex("322A64"), secondary=Hex("64DFDF") }
        };
    }

    private static MonsterSpec[] BuildSpecsM091M101()
    {
        return new MonsterSpec[]
        {
            new MonsterSpec { id="M091", name="Pyrebison", species="Bisão de Brasas", description="Bisão massivo com nuvem de fumaça presa entre seus dois chifres.", element="Fogo", biome="Estepe Vulcânica", rarity="Épica", health=224, attack=39, defense=38, speed=13, experience=286, abilities=new[]{"Brabeza Vulcânica","Chifre Fumegante"}, passive="Pele em Brasas", dungeon="Estepe da Forja", habitat="Planícies vulcânicas", primary=Hex("6A1B18"), secondary=Hex("FF8C42") },
            new MonsterSpec { id="M092", name="Glacieraptor", species="Raptor Glacial", description="Predador veloz com lâminas de gelo preso a cada articulação.", element="Gelo", biome="Serra Congelada", rarity="Épica", health=196, attack=42, defense=27, speed=33, experience=292, abilities=new[]{"Garra de Serra","Salto Congelante"}, passive="Frio Dinâmico", dungeon="Serra Cortante", habitat="Montanhas geladas", primary=Hex("4A86A8"), secondary=Hex("D8F3FF") },
            new MonsterSpec { id="M093", name="Thornking", species="Rei Espinhoso", description="Quimera vegetal coroada por espinhos largos e frutos defensivos.", element="Natureza", biome="Trono Selvagem", rarity="Lendária", health=232, attack=40, defense=40, speed=14, experience=318, abilities=new[]{"Coroa Espinhosa","Lei das Raízes"}, passive="Realeza Verde", dungeon="Trono da Selva", habitat="Selvas primárias", primary=Hex("31572C"), secondary=Hex("A2D729") },
            new MonsterSpec { id="M094", name="Voltwyvern", species="Wyvern Condutor", description="Wyvern aerodinâmico com placa central que transforma vento em carga.", element="Eletrico", biome="Ninho Elétrico", rarity="Lendária", health=207, attack=45, defense=29, speed=35, experience=324, abilities=new[]{"Asa Condutora","Placa Tempestuosa"}, passive="Aerogerador", dungeon="Ninho da Tempestade", habitat="Altitudes elétricas", primary=Hex("2D4F73"), secondary=Hex("F7E642") },
            new MonsterSpec { id="M095", name="Titanstone", species="Colosso Pétreo", description="Gigante antigo feito de placas continentais empilhadas.", element="Terra", biome="Morro Titanico", rarity="Lendária", health=246, attack=41, defense=43, speed=10, experience=330, abilities=new[]{"Passo Continental","Manto Pétreo"}, passive="Peso da Terra", dungeon="Sala do Titã", habitat="Montanhas profundas", primary=Hex("62564D"), secondary=Hex("BDB7A7") },
            new MonsterSpec { id="M096", name="Trenchmaw", species="Predador da Fossa", description="Predador marinho de mandíbula segmentada que vive em pressão extrema.", element="Agua", biome="Fossa Final", rarity="Lendária", health=238, attack=46, defense=35, speed=27, experience=336, abilities=new[]{"Mandíbula Pressão","Explosão Abissal"}, passive="Presente do Abismo", dungeon="Fossa Eterna", habitat="Oceanos extremos", primary=Hex("123F5A"), secondary=Hex("48CAE4") },
            new MonsterSpec { id="M097", name="Eclipsex", species="Quimera do Eclipse", description="Predador angular que existe parcialmente fora do último raio de luz.", element="Sombrio", biome="Eclipse Perfeito", rarity="Lendária", health=219, attack=48, defense=31, speed=32, experience=342, abilities=new[]{"Mordida Eclipse","Fase Sem Luz"}, passive="Ponto de Sombra", dungeon="Catacumba Eclipse", habitat="Zonas eclipsadas", primary=Hex("1C1626"), secondary=Hex("7B2CBF") },
            new MonsterSpec { id="M098", name="Helionyx", species="Serafim Solar", description="Entidade alada formada por um núcleo dourado e asas prismáticas.", element="Luz", biome="Núcleo Dourado", rarity="Lendária", health=220, attack=44, defense=33, speed=34, experience=346, abilities=new[]{"Hálito Helionyx","Aurora Dividida"}, passive="Núcleo Dourado", dungeon="Templo do Sol Negro", habitat="Picos celestes", primary=Hex("C49A20"), secondary=Hex("FFF7AD") },
            new MonsterSpec { id="M099", name="Omegaunit", species="Sentinela Ômega", description="Máquina final de múltiplos braços construída para manter um selo industrial.", element="Metal", biome="Fortaleza Ômega", rarity="Lendária", health=250, attack=43, defense=42, speed=18, experience=352, abilities=new[]{"Protocolo Ômega","Braço de Selo"}, passive="Reinicialização", dungeon="Fortaleza Central", habitat="Instalações finais", primary=Hex("3F4850"), secondary=Hex("D6A75A") },
            new MonsterSpec { id="M100", name="Abyssalman", species="Arquimago do Abismo", description="Mago encapuzado cercado por páginas de vazio e uma coroa gravitacional.", element="Arcano", biome="Abyssus Rift", rarity="Lendária", health=230, attack=49, defense=34, speed=30, experience=360, abilities=new[]{"Leitura do Vazio","Coroa Gravítica"}, passive="Página Aberta", dungeon="Biblioteca do Abismo", habitat="Fendas finais", primary=Hex("17144B"), secondary=Hex("00F5D4") },
            new MonsterSpec { id="M101", name="Worldroot", species="Guardião do Eixo", description="Colosso vivo que entrelaça raiz, pedra, mar, fogo e céu em um único núcleo.", element="Equilibrio", biome="Eixo Primevo", rarity="Mítica", health=260, attack=50, defense=45, speed=22, experience=400, abilities=new[]{"Raiz do Mundo","Eixo Elemental"}, passive="Ordem Primeva", dungeon="Núcleo do Mundo", habitat="Todos os biomas", primary=Hex("4C5B3B"), secondary=Hex("F4D35E") }
        };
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
            case "M061":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "LaminaCinza", root, new Vector3(i*0.52f,0.78f,0.30f), new Vector3(0.10f,0.52f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*44));
                break;
            case "M062":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "GalhoCriostatico", root, new Vector3(i*0.25f,1.76f,0.02f), new Vector3(0.10f,0.40f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*26));
                break;
            case "M063":
                CreateMaterialPart(PrimitiveType.Sphere, "GaleaMicelial", root, new Vector3(0,1.74f,-0.02f), new Vector3(0.32f,0.18f,0.32f), spec.secondary);
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "HasteEsporica", root, new Vector3(i*0.38f,1.36f,-0.20f), new Vector3(0.10f,0.34f,0.10f), spec.secondary, Quaternion.Euler(10,i*12,0));
                break;
            case "M064":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaIonica", root, new Vector3(i*0.58f,1.12f,-0.02f), new Vector3(0.14f,0.50f,0.06f), spec.secondary, Quaternion.Euler(0,0,i*32));
                break;
            case "M065":
                CreateMaterialPart(PrimitiveType.Cylinder, "BrocaObsidiana", root, new Vector3(0,0.82f,0.48f), new Vector3(0.20f,0.48f,0.20f), spec.secondary, Quaternion.Euler(72,0,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PataBroca", root, new Vector3(i*0.46f,0.36f,0.08f), new Vector3(0.16f,0.38f,0.16f), spec.secondary);
                break;
            case "M066":
                for (int i=-2;i<=2;i++) CreateMaterialPart(PrimitiveType.Capsule, "SegmentoSalino", root, new Vector3(i*0.14f,0.76f,-0.42f-i*0.04f), new Vector3(0.11f,0.34f,0.11f), spec.secondary, Quaternion.Euler(50,i*10,0));
                break;
            case "M067":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "MembranaMorcego", root, new Vector3(i*0.62f,1.05f,-0.02f), new Vector3(0.18f,0.56f,0.06f), spec.secondary, Quaternion.Euler(0,0,i*38));
                break;
            case "M068":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PlacaFoliar", root, new Vector3(i*0.28f,1.18f,-0.02f), new Vector3(0.12f,0.44f,0.08f), spec.secondary, Quaternion.Euler(0,0,i*16));
                break;
            case "M069":
                for (int i=-1;i<=1;i+=2) {
                    CreateMaterialPart(PrimitiveType.Cube, "PinçaAutomata", root, new Vector3(i*0.52f,0.74f,0.34f), new Vector3(0.28f,0.13f,0.38f), spec.secondary, Quaternion.Euler(0,0,i*20));
                    CreateMaterialPart(PrimitiveType.Capsule, "SensorPinça", root, new Vector3(i*0.22f,1.68f,0.02f), new Vector3(0.06f,0.28f,0.06f), spec.secondary, Quaternion.Euler(0,0,i*18));
                }
                break;
            case "M070":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "EspelhoRift", root, new Vector3(i*0.46f,1.05f,-0.16f), new Vector3(0.32f,0.52f,0.08f), spec.secondary, Quaternion.Euler(0,0,i*18));
                break;
            case "M071":
                CreateMaterialPart(PrimitiveType.Capsule, "ChifreCalcinado", root, new Vector3(0,1.66f,0.28f), new Vector3(0.16f,0.58f,0.16f), spec.secondary, Quaternion.Euler(38,0,0));
                break;
            case "M072":
                for (int i=-1;i<=1;i++) CreateMaterialPart(PrimitiveType.Capsule, "CaudaPolar", root, new Vector3(i*0.22f,0.68f,-0.54f), new Vector3(0.12f,0.48f,0.12f), spec.secondary, Quaternion.Euler(68,i*12,0));
                break;
            case "M073":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "FaceTotem", root, new Vector3(i*0.36f,1.20f,0.02f), new Vector3(0.30f,0.54f,0.26f), spec.secondary);
                break;
            case "M074":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "LaminaKelp", root, new Vector3(i*0.18f,1.12f,-0.20f), new Vector3(0.10f,0.50f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*18));
                break;
            case "M075":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Sphere, "CoroaSeixo", root, new Vector3(i*0.12f,1.76f,0.02f), new Vector3(0.16f,0.16f,0.16f), spec.secondary);
                break;
            case "M076":
                CreateMaterialPart(PrimitiveType.Capsule, "CorpoLeviatã", root, new Vector3(0,1.02f,-0.04f), new Vector3(0.68f,0.28f,0.54f), spec.secondary, Quaternion.Euler(70,0,0));
                break;
            case "M077":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PernaCasca", root, new Vector3(i*0.48f,0.58f,0.10f), new Vector3(0.10f,0.46f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*34));
                break;
            case "M078":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "LanternaAsa", root, new Vector3(i*0.58f,1.10f,-0.02f), new Vector3(0.14f,0.52f,0.08f), spec.secondary, Quaternion.Euler(0,0,i*30));
                break;
            case "M079":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "MandibulaLiga", root, new Vector3(i*0.30f,1.18f,0.36f), new Vector3(0.12f,0.38f,0.12f), spec.secondary, Quaternion.Euler(20,0,i*-12));
                break;
            case "M080":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "FaceOraculo", root, new Vector3(i*0.42f,1.06f,0.02f), new Vector3(0.34f,0.34f,0.34f), spec.secondary, Quaternion.Euler(0,i*18,0));
                break;
            case "M081":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "PinçaCaldeira", root, new Vector3(i*0.56f,0.74f,0.34f), new Vector3(0.32f,0.16f,0.40f), spec.secondary, Quaternion.Euler(0,0,i*26));
                break;
            case "M082":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PresaNevada", root, new Vector3(i*0.24f,1.18f,0.42f), new Vector3(0.10f,0.42f,0.10f), spec.secondary, Quaternion.Euler(24,0,i*-10));
                break;
            case "M083":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "NoCipo", root, new Vector3(i*0.16f,0.82f,-0.44f-i*0.03f), new Vector3(0.12f,0.38f,0.12f), spec.secondary, Quaternion.Euler(60,i*10,0));
                break;
            case "M084":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "OrelhaEstatica", root, new Vector3(i*0.20f,1.76f,0.02f), new Vector3(0.10f,0.46f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*14));
                break;
            case "M085":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "CristalDorsal", root, new Vector3(i*0.16f,1.34f,-0.20f), new Vector3(0.13f,0.40f,0.13f), spec.secondary, Quaternion.Euler(12,i*10,0));
                break;
            case "M086":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "JubaTidal", root, new Vector3(i*0.30f,1.34f,-0.18f), new Vector3(0.16f,0.44f,0.16f), spec.secondary, Quaternion.Euler(0,0,i*22));
                break;
            case "M087":
                for (int i=-1;i<=1;i+=2) {
                    CreateMaterialPart(PrimitiveType.Capsule, "PernaTecelã", root, new Vector3(i*0.50f,0.58f,0.12f), new Vector3(0.10f,0.46f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*38));
                    CreateMaterialPart(PrimitiveType.Capsule, "PernaTecelã", root, new Vector3(i*0.44f,0.58f,-0.30f), new Vector3(0.10f,0.46f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*-38));
                }
                break;
            case "M088":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "GalhoAurora", root, new Vector3(i*0.24f,1.76f,0.02f), new Vector3(0.10f,0.42f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*24));
                break;
            case "M089":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "PresaPistao", root, new Vector3(i*0.30f,1.16f,0.42f), new Vector3(0.12f,0.48f,0.12f), spec.secondary, Quaternion.Euler(24,0,i*-10));
                break;
            case "M090":
                CreateMaterialPart(PrimitiveType.Capsule, "AgulhaOnirica", root, new Vector3(0,1.16f,0.20f), new Vector3(0.08f,0.68f,0.08f), spec.secondary, Quaternion.Euler(22,0,0));
                break;
            case "M091":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "ChifreBisao", root, new Vector3(i*0.30f,1.62f,0.12f), new Vector3(0.14f,0.48f,0.14f), spec.secondary, Quaternion.Euler(0,0,i*22));
                break;
            case "M092":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "GarraGlacial", root, new Vector3(i*0.48f,0.42f,0.18f), new Vector3(0.10f,0.44f,0.10f), spec.secondary, Quaternion.Euler(0,0,i*28));
                break;
            case "M093":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "EspinhoReal", root, new Vector3(i*0.18f,1.56f,-0.10f), new Vector3(0.12f,0.44f,0.12f), spec.secondary, Quaternion.Euler(-12,i*12,0));
                break;
            case "M094":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaWyvern", root, new Vector3(i*0.66f,1.14f,-0.04f), new Vector3(0.16f,0.58f,0.08f), spec.secondary, Quaternion.Euler(0,0,i*34));
                break;
            case "M095":
                CreateMaterialPart(PrimitiveType.Cube, "MantoTitanico", root, new Vector3(0,1.10f,-0.20f), new Vector3(0.86f,0.62f,0.38f), spec.secondary);
                break;
            case "M096":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "MandibulaFossa", root, new Vector3(i*0.24f,1.12f,0.44f), new Vector3(0.30f,0.16f,0.34f), spec.secondary, Quaternion.Euler(0,0,i*10));
                break;
            case "M097":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "BracoEclipse", root, new Vector3(i*0.52f,0.78f,0.10f), new Vector3(0.12f,0.52f,0.12f), spec.secondary, Quaternion.Euler(0,0,i*40));
                break;
            case "M098":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "AsaHelionyx", root, new Vector3(i*0.64f,1.12f,-0.02f), new Vector3(0.14f,0.64f,0.08f), spec.secondary, Quaternion.Euler(0,0,i*32));
                break;
            case "M099":
                for (int i=-2;i<=2;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "BracoOmega", root, new Vector3(i*0.30f,0.82f,0.12f), new Vector3(0.12f,0.48f,0.12f), spec.secondary, Quaternion.Euler(0,0,i*18));
                break;
            case "M100":
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Cube, "PaginaVazio", root, new Vector3(i*0.42f,1.04f,-0.16f), new Vector3(0.34f,0.48f,0.06f), spec.secondary, Quaternion.Euler(0,0,i*16));
                break;
            case "M101":
                CreateMaterialPart(PrimitiveType.Cylinder, "NucleoMundial", root, new Vector3(0,1.20f,-0.10f), new Vector3(0.52f,0.18f,0.52f), spec.secondary, Quaternion.Euler(70,0,0));
                for (int i=-1;i<=1;i+=2) CreateMaterialPart(PrimitiveType.Capsule, "RaizMundial", root, new Vector3(i*0.48f,0.38f,0.12f), new Vector3(0.16f,0.46f,0.16f), spec.secondary, Quaternion.Euler(0,0,i*26));
                break;
        }
    }

    private static void WriteCatalogM061M101(MonsterSpec[] generatedSpecs, int firstId, int lastId)
    {
        var catalog = new CatalogFile { totalPlanned = 101 };
        var lookup = new Dictionary<string, MonsterSpec>();
        foreach (var spec in generatedSpecs) lookup[spec.id] = spec;

        for (int i = 1; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            string name = GetExistingOrNewMonsterName(id);
            bool completed = i <= 60 && GetExistingOrNewMonsterName(id) != "" || i >= firstId && i <= lastId && lookup.ContainsKey(id);
            string prefab = completed ? "Assets/Monsters/Prefabs/" + id + "_" + name + ".prefab" : "";
            string data = completed ? "Assets/Monsters/Data/" + id + "_" + name + ".asset" : "";

            if (completed && i >= firstId && i <= lastId)
            {
                string expectedPrefab = "Assets/Monsters/Prefabs/" + id + "_" + lookup[id].name + ".prefab";
                string expectedData = "Assets/Monsters/Data/" + id + "_" + lookup[id].name + ".asset";
                completed = AssetDatabase.LoadAssetAtPath<GameObject>(expectedPrefab) != null && AssetDatabase.LoadAssetAtPath<MonsterData>(expectedData) != null;
                name = lookup[id].name;
                prefab = completed ? expectedPrefab : "";
                data = completed ? expectedData : "";
            }

            catalog.monsters.Add(new CatalogEntry
            {
                monsterId = id,
                monsterName = completed ? name : "",
                status = completed ? "completed" : "pending",
                prefab = prefab,
                data = data,
                evolutionTarget = ""
            });
        }
        File.WriteAllText(MonsterRoot + "/Data/MonsterCatalog.json", JsonUtility.ToJson(catalog, true));
    }

    private static void WriteProgressM061M101(MonsterSpec[] specs, int firstId, int lastId, string batchName, bool markFullyCreated)
    {
        var progress = new ProgressFile
        {
            totalPlanned = 101,
            completedMonsterCreation = false,
            referenceStatus = "Nenhum spritesheet, PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE confirmado no workspace. M001-M101 usam designs 3D originais sem evolucoes inferidas.",
            status = "Lotes M061-M101 em progresso; " + batchName + " gerado."
        };

        for (int i = 1; i <= 101; i++)
        {
            string id = "M" + i.ToString("D3");
            bool completed = i <= 60 && GetExistingOrNewMonsterName(id) != "";
            if (!completed && i >= firstId && i <= lastId)
            {
                var spec = Array.Find(specs, item => item.id == id);
                if (spec != null)
                {
                    string prefab = "Assets/Monsters/Prefabs/" + id + "_" + spec.name + ".prefab";
                    string data = "Assets/Monsters/Data/" + id + "_" + spec.name + ".asset";
                    completed = AssetDatabase.LoadAssetAtPath<GameObject>(prefab) != null && AssetDatabase.LoadAssetAtPath<MonsterData>(data) != null;
                }
            }
            if (completed) progress.completedIds.Add(id); else progress.pendingIds.Add(id);
        }

        progress.nextPendingId = progress.pendingIds.Count > 0 ? progress.pendingIds[0] : "";
        progress.completedMonsterCreation = progress.pendingIds.Count == 0;
        progress.currentBatch.AddRange(Array.ConvertAll(specs, spec => spec.id));
        progress.pendingIssues.Add("Confirmar referencias visuais externas antes de definir evolucoes.");
        progress.pendingIssues.Add(markFullyCreated ? "Criar lote M071-M080." : "Validar prefabs e continuar o proximo lote pendente.");

        for (int start = 1; start <= 101; start += 10)
        {
            int end = start == 91 ? 101 : start + 9;
            if (start == 31) { end = 40; }
            string batch = "M" + start.ToString("D3") + "-M" + end.ToString("D3");
            bool oldBatch = start <= 60;
            progress.batches.Add(new Dictionary<string, object> {
                {"batch", batch}, {"status", oldBatch ? "completed" : (start >= firstId && start <= lastId ? "completed" : "pending")},
                {"ids", oldBatch ? GetIdRange(start, end) : (start >= firstId && start <= lastId ? Array.ConvertAll(specs, spec => spec.id) : GetIdRange(start, end))},
                {"models", "Hierarquias 3D distintas com colliders, pivot VR e animacao procedural"}, {"prefabs", oldBatch || (start >= firstId && start <= lastId) ? "Assets/Monsters/Prefabs/" + batch : "Pendente"}, {"evolutions", "Nenhuma definida; referencias insuficientes"}
            });
        }
        File.WriteAllText(MonsterRoot + "/Data/MonsterCreationProgress.json", JsonUtility.ToJson(progress, true));
    }

    private static string[] GetIdRange(int first, int last)
    {
        var ids = new List<string>();
        for (int i = first; i <= last; i++) ids.Add("M" + i.ToString("D3"));
        return ids.ToArray();
    }

    private static string GetExistingOrNewMonsterName(string id)
    {
        var known = new Dictionary<string,string> {
            {"M001","Brumar"},{"M002","Pyrrik"},{"M003","Folhurno"},{"M004","Voltaris"},{"M005","Arenox"},{"M006","Nymora"},{"M007","Cravel"},{"M008","Celestia"},{"M009","Mordrill"},{"M010","Sopor"},
            {"M011","Solnix"},{"M012","Glacivex"},{"M013","Mossgrim"},{"M014","Kairo"},{"M015","Terragon"},{"M016","Corallin"},{"M017","Noxara"},{"M018","Luxwing"},{"M019","Ferrovul"},{"M020","Astralyn"},
            {"M021","Cindrak"},{"M022","Frosthorn"},{"M023","Sylvaro"},{"M024","Voltrik"},{"M025","Geodrum"},{"M026","Maridune"},{"M027","Umbryx"},{"M028","Solara"},{"M029","Ferrugrim"},{"M030","Aetheron"},
            {"M031","Vulkarn"},{"M032","Borealis"},{"M033","Thornback"},{"M034","Stormule"},{"M035","Quarzard"},{"M036","Pelagryn"},{"M037","Vesperak"},{"M038","Heliora"},{"M039","Cogwraith"},{"M040","Nyxvault"},
            {"M041","Pyrolisk"},{"M042","Frostbite"},{"M043","Venophyll"},{"M044","Ampereon"},{"M045","Basalith"},{"M046","Shellwave"},{"M047","Duskfang"},{"M048","Prismbee"},{"M049","Gearfin"},{"M050","Voidloom"},
            {"M051","Embermaw"},{"M052","Cryoseal"},{"M053","Mycelion"},{"M054","Galvanox"},{"M055","Geodeclaw"},{"M056","Nautira"},{"M057","Grimowl"},{"M058","Sunscarab"},{"M059","Rivetray"},{"M060","Nullwyrm"}
        };
        if (known.TryGetValue(id, out var name)) return name;
        for (int i = 61; i <= 101; i++)
        {
            if (id == "M"+i.ToString("D3"))
            {
                foreach (var spec in new[] {BuildSpecsM061M070(), BuildSpecsM071M080(), BuildSpecsM081M090(), BuildSpecsM091M101()})
                    foreach (var item in spec) if (item.id == id) return item.name;
            }
        }
        return "";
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
