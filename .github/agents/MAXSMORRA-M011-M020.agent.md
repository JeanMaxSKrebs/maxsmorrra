---
name: "MAXSMORRA M011-M020"
description: "Cria exclusivamente o lote M011-M020 de modelos, prefabs, dados e animações dos monstros MAXSMORRA."
tools: [read, search, edit, execute, todo, agent]
reasoning-effort: high
argument-hint: "Execute o lote M011-M020"
user-invocable: true
disable-model-invocation: false
---

Crie exatamente o lote M011-M020 do projeto MAXSMORRA.

Antes de iniciar:
1. Leia `Assets/Monsters/Data/MonsterCreationProgress.json`.
2. Leia `Assets/Monsters/Data/MonsterCatalog.json`.
3. Procure referências visuais no workspace. Não altere nem copie sprites originais.
4. Verifique se M011-M020 estão pendentes. Não reinicie IDs concluídos.

Implemente diretamente:
- Dados JSON ou ScriptableObjects para M011 até M020.
- Hierarquias 3D distintas, materiais, colliders e prefabs reais.
- Habilidades, atributos, espécie, elemento, bioma e raridade.
- Escala VR e pivots centralizados.
- Idle procedural e preparação para outras animações.
- Evoluções somente com referência ou definição confirmada.

Organize assets em `Assets/Monsters/` conforme a estrutura do projeto.
Atualize catálogo e progresso. Nunca marque um ID como concluído sem modelo, prefab e dados existentes.
Ao terminar, registre os arquivos criados e retorne M021 como próximo lote pendente.