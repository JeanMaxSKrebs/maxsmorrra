# Prompt para Copilot Agent — MAXSMORRA Build Menu + KayKit

Trabalhe nesta branch: `feature/menu-construcao-kaykit`.

Leia primeiro:
- `Docs/BUILD_MENU_KAYKIT_SPEC.md`
- `Assets/Scripts/Dungeon/DungeonBuilderManager.cs`
- `Assets/Scripts/Dungeon/DungeonBuildController.cs`
- `Assets/Scripts/Dungeon/DungeonBuildItem.cs`
- `Assets/Scripts/Dungeon/DungeonGrid.cs`
- `Assets/Scripts/Dungeon/DungeonPlacementPreview.cs` (se existir)

## Regra de segurança

O agente de monstros está trabalhando em M001–M101. NÃO interrompa, reinicie, renomeie, mova ou sobrescreva arquivos desse pipeline. Não mexa em `Assets/Monsters/`, `.github/agents/` nem nos arquivos de progresso/catálogo de monstros. Trabalhe somente no menu de construção, catálogo de itens e integração KayKit.

## Etapa 1 — Auditoria, sem modificar assets

1. Localize os três pacotes KayKit no workspace, inclusive a pasta `KayKit` mencionada pelo usuário.
2. Liste modelos, FBX/OBJ, texturas, materiais, prefabs, cenas de demonstração e licenças.
3. Identifique se os arquivos estão dentro de `Assets/`. Arquivos fora de `Assets/` não são importados pelo Unity.
4. Não invente nomes de modelos. Não assuma que todos os três pacotes foram extraídos corretamente.
5. Crie/atualize `Assets/Art/ThirdParty/KayKit/RELATORIO_INTEGRACAO.md` com caminhos reais e status de cada pacote.
6. Se os arquivos não estiverem no workspace, pare a integração dos modelos e informe exatamente o que falta; continue somente com a estrutura de código/documentação que não dependa deles.

## Etapa 2 — Entender o sistema atual

Inspecione os scripts listados na especificação. O repositório já possui um protótipo de menu em `DungeonBuilderManager.cs` e scripts de grade/posicionamento. Não crie um segundo sistema paralelo. Faça um plano curto de mudanças e só então implemente.

## Etapa 3 — Catálogo de itens

Implemente um catálogo orientado a dados para os itens de construção. Cada entrada deve conter ID estável, nome, categoria, prefab real, preview opcional, tamanho na grade, rotação e pacote de origem. Use ScriptableObjects ou arquitetura equivalente compatível com a versão Unity do projeto. Não crie entradas que apontem para arquivos inexistentes.

Categorias: Estruturas, Decoração, Armadilhas, Itens, Natureza e Salas/Ambientes. Categorias vazias devem ficar ocultas/desativadas. Monstros não devem ser reimplementados aqui.

## Etapa 4 — Menu VR

Evolua o menu existente para:
- painel World Space com estética MAXSMORRA (roxo/azul escuro, detalhes dourados);
- navegação por categorias;
- cartões grandes com miniatura real do prefab, nome e dimensão;
- botões grandes e legíveis para selecionar, girar, construir, cancelar, remover e fechar;
- interação compatível com XR Interaction Toolkit/Input Actions já instalado;
- painel que possa ser aberto/fechado sem bloquear a visão do jogador.

Não dependa somente de `Camera.main`, mouse ou teclado. Reutilize os interactors e ações XR que já existirem. Se a configuração atual não permitir alguma interação, documente a limitação em vez de quebrar o XR Origin.

## Etapa 5 — Integração dos modelos

Para cada modelo escolhido:
- gerar prefab dentro das pastas sugeridas na especificação;
- manter materiais/texturas e licença/créditos;
- corrigir escala/pivô somente quando necessário;
- configurar colliders simples e adequados;
- configurar preview sem collider bloqueante;
- testar snap e colisão;
- evitar excesso de polígonos, materiais e luzes para Meta Quest 2/3.

## Etapa 6 — Testes e entrega

- Compilar/validar scripts no Editor, sem alegar que um build de headset foi feito se não foi.
- Testar seleção, preview, snap, rotação 90°, colocação, cancelamento e remoção.
- Confirmar que a cena original, o fluxo 00_Introduction -> 01_MainMenu -> 02_DungeonBuilder e os sistemas XR continuam intactos.
- Registrar arquivos criados/modificados e passos de teste em `Docs/BUILD_MENU_KAYKIT_TESTS.md`.
- Não fazer merge para `main`. Deixar tudo nesta branch para revisão.

## Prioridade

Primeiro faça a auditoria e o menu funcional usando os assets que realmente existem. Depois amplie o catálogo. Se houver qualquer dúvida sobre um prefab ou interação XR, preserve o projeto e documente a pendência em vez de improvisar.
