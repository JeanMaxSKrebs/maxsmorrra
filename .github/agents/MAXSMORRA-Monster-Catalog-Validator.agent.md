---
name: "MAXSMORRA Monster Catalog Validator"
description: "Valida os 101 monstros, IDs, prefabs, dados, materiais, colliders, evoluções e progresso do MAXSMORRA."
tools: [read, search, edit, execute, todo]
reasoning-effort: high
argument-hint: "Valide o catálogo completo M001-M101"
user-invocable: true
disable-model-invocation: false
---

Valide os 101 monstros do MAXSMORRA sem criá-los novamente.

Verifique:
1. IDs M001-M101 presentes no catálogo sem duplicações.
2. Nomes duplicados.
3. IDs marcados como concluídos com prefab, dados e modelo existentes.
4. Materiais e referências quebradas.
5. Prefabs com escala, pivot e collider apropriados.
6. Evoluções confirmadas somente por referência ou definição real.
7. Scripts C# sem erros visíveis.
8. Consistência entre catálogo e progresso.

Corrija apenas inconsistências verificáveis. Nunca marque pendências como concluídas apenas por existência de JSON. Ao terminar, informe concluídos, pendentes, arquivos inválidos e próximo ID necessário.