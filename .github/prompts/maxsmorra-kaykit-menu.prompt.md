---
mode: agent
description: Integra os pacotes KayKit ao menu VR e ao mundo MAXSMORRA
---

# Objetivo

Concluir a integração dos 3 pacotes KayKit já disponíveis no workspace:

1. KayKit - Dungeon Pack
2. KayKit - RPG Tools Bits
3. KayKit - Forest Nature Pack

O resultado deve ser um mundo VR navegável com floresta real, monstros reais e um menu de construção baseado nos modelos KayKit.

# Estado confirmado

- ZIPs existem na raiz do projeto.
- Os FBX foram extraídos em `Assets/KayKit/Dungeon`, `Assets/KayKit/RPGTools` e `Assets/KayKit/ForestNature`.
- Existem 365 modelos 3D FBX/OBJ/GLB/GLTF.
- Existem prefabs gerados de M001-M101 em `Assets/Monsters/Resources/Monsters`.
- O organizador existente é `Assets/Editor/KayKitAssetOrganizer.cs`.
- O gerador do mundo é `Assets/Scripts/Dungeon/DungeonBuilderManager.cs`.
- A cena principal do jogo é `Assets/Scenes/02_DungeonBuilder.unity`.

# Tarefas obrigatórias

1. Execute `MAXSMORRA/KayKit/Organizar Prefabs e Atlas` no Unity Editor.
2. Gere prefabs em:
   - `Assets/Prefabs/Dungeon/KayKit/Structures`
   - `Assets/Prefabs/Dungeon/KayKit/Furniture`
   - `Assets/Prefabs/Dungeon/KayKit/Props`
   - `Assets/Prefabs/Dungeon/KayKit/Traps`
   - `Assets/Prefabs/Dungeon/KayKit/Loot`
   - `Assets/Prefabs/RPGTools`
   - `Assets/Prefabs/Forest/Trees`
   - `Assets/Prefabs/Forest/Rocks`
   - `Assets/Prefabs/Forest/Grass`
   - `Assets/Prefabs/Forest/Bushes`
3. Gere espelhos dos prefabs em `Assets/Resources/KayKit/Dungeon`, `Assets/Resources/KayKit/RPGTools` e `Assets/Resources/KayKit/ForestNature`.
4. Atualize `DungeonBuilderManager` para:
   - criar piso amplo e visível no início da cena;
   - gerar árvores, arbustos e rochas KayKit em posições aleatórias;
   - manter paredes, pilares e estruturas opcionais como itens de construção;
   - instanciar monstros M001-M101 reais por `Resources.Load`, sem depender de placeholders;
   - distribuir tesouros, ferramentas, armas e itens RPG Tools;
   - mostrar as categorias `NATUREZA`, `MONSTROS`, `ITENS`, `DUNGEON` e `MENU`;
   - preservar os modos Deus e Sobrevivência.
5. No modo Deus, permita colocar e remover modelos KayKit e monstros com grid, preview, confirmar e cancelar.
6. No modo Sobrevivência, mantenha os itens disponíveis, mas não permita remover cenários criados pelo sistema.
7. Não marque como concluído nenhum asset que não possua prefab ou modelo real confirmados no filesystem.
8. Não reutilize ZIP ou modelo externo como prova de geração. Confirme as pastas e prefabs físicos.

# Regras de integridade

- Não reinicie nem regenere M001-M060.
- Não altere dados, nomes ou prefabs dos monstros já existentes sem necessidade.
- Não defina evoluções sem referências visuais confirmadas.
- Preserve a cena `00_Introduction`, `01_MainMenu` e `02_DungeonBuilder`.
- Use o URP/Lit ou um shader existente para materiais KayKit.
- Adicione colliders e pivots VR sem alterar o modelo original.
- Mantenha a compatibilidade Android ARM64 e Meta Quest.

# Validação

Antes de gerar APK:

1. Execute o menu KayKit no Unity Editor.
2. Abra `02_DungeonBuilder.unity`.
3. Confirme no Inspector/Hierarchy:
   - piso;
   - árvores KayKit;
   - monstros reais;
   - ferramentas KayKit;
   - menu World Space;
   - manager `DungeonBuilderManager` ativo.
4. Execute o Play Mode e confira que a floresta não fica vazia.
5. Verifique no Console se não existem erros de shader, null prefab ou Resources ausentes.
6. Gere o APK Android apenas depois da validação.
7. Valide `Builds/Android/MAXSMORRA.apk` com `unzip -t`.

# Prompt curto para o usuário

Use esta instrução ao iniciar uma nova sessão:

```text
Abra o projeto Unity MAXSMORRA, integre os pacotes KayKit já extraídos em Assets/KayKit/Dungeon, Assets/KayKit/RPGTools e Assets/KayKit/ForestNature ao menu VR e ao runtime da cena 02_DungeonBuilder. Use prefabs reais, confirme o filesystem, mantenha M001-M101 existentes e gere piso, floresta, monstros, itens, ferramentas e construção World Space. Não reinicie batches anteriores. Execute a validação no Play Mode e só faça build Android após confirmar que a cena não está vazia.
```
