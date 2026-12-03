# MAXSMORRA — Menu de construção e catálogo KayKit

## Objetivo

Evoluir o menu provisório de construção para uma interface VR funcional, legível e confortável em Meta Quest 2/3. O menu deve apresentar itens reais encontrados nos três pacotes instalados pelo usuário:

1. KayKit - Dungeon Pack
2. KayKit - RPG Tools Bits
3. KayKit - Forest Nature Pack

**Não presumir nomes de arquivos, modelos ou prefabs.** Primeiro auditar os arquivos disponíveis no projeto local. Se um pacote estiver fora de `Assets/`, identificar sua localização e propor a cópia para `Assets/Art/ThirdParty/KayKit/`, preservando pastas, arquivos de licença e créditos.

## Direção visual

- Fantasia cartoon/low-poly, coerente com MAXSMORRA.
- Painel World Space preso à mão esquerda ou posicionado à frente do jogador, sem bloquear a visão.
- Fundo escuro roxo-azulado, detalhes dourados, botões grandes e ícones/miniaturas dos modelos.
- Texto em português do Brasil, alto contraste e tamanho confortável em VR.
- Evitar menus 2D pequenos, excesso de texto e dependência de mouse/teclado.

## Categorias do catálogo

| Categoria | Conteúdo esperado | Pacote provável (confirmar no inventário) |
|---|---|---|
| Estruturas | pisos, paredes, cantos, portas, arcos, pilares, escadas | Dungeon Pack |
| Decoração | barris, caixas, móveis, tochas, objetos decorativos | Dungeon Pack / RPG Tools Bits |
| Armadilhas | mecanismos, obstáculos e objetos que possam virar armadilhas | verificar os modelos disponíveis; não inventar |
| Itens | ferramentas, armas, recursos e objetos pequenos | RPG Tools Bits |
| Natureza | árvores, pedras, plantas, flores, cogumelos | Forest Nature Pack |
| Salas e ambientes | conjuntos modulares e peças para compor salas/corredores | Dungeon Pack |
| Monstros | catálogo existente de monstros MAXSMORRA | integrar depois, sem alterar o pipeline de criação atual |

Categorias sem itens encontrados devem aparecer desativadas ou ocultas, nunca preenchidas com modelos falsos.

## Fluxo esperado

1. Abrir o menu de construção.
2. Escolher uma categoria.
3. Ver cartões dos itens disponíveis com miniatura, nome e dimensão/pegada na grade.
4. Selecionar um item e gerar preview translúcido (ghost).
5. Apontar para o local desejado; preview deve encaixar na grade.
6. Mostrar estado válido/inválido com cores e feedback visual.
7. Girar em incrementos de 90 graus.
8. Confirmar colocação ou cancelar.
9. Remover uma peça já colocada usando ferramenta de remoção.
10. Fechar/reabrir o menu sem perder a seleção indevidamente.

## Requisitos técnicos

- Inspecionar primeiro `DungeonBuilderManager.cs`, `DungeonBuildController.cs`, `DungeonBuildItem.cs`, `DungeonGrid.cs` e `DungeonPlacementPreview.cs`.
- Reutilizar e corrigir os sistemas existentes; não criar um segundo gerenciador concorrente.
- Não substituir nem quebrar XR Origin, XR Interaction Toolkit, Input Actions, cenas, fluxo de introdução/menu ou sistema de monstros.
- Usar interação XR (ray/direct interactor ou mecanismo já configurado no projeto), sem depender exclusivamente de `Camera.main` e mouse.
- Verificar se o projeto usa uGUI ou UI Toolkit e manter compatibilidade com a configuração atual.
- Criar ScriptableObject de catálogo ou estrutura equivalente para registrar: ID estável, nome, categoria, prefab, preview, dimensões da grade, rotação permitida, custo futuro e origem/pacote.
- Não criar custo/moeda funcional nesta etapa; apenas deixar campo opcional preparado.
- Prefabs devem ter escala consistente, colliders adequados, pivô coerente e materiais compatíveis com o pipeline renderizador atual.
- Desativar colliders no preview e evitar que o preview bloqueie o raycast.
- Validar sobreposição com objetos colocados e terreno; não permitir colocação dentro do jogador.
- Otimizar materiais, luzes, draw calls e complexidade para Quest.
- Não alterar o sistema de monstros nem os lotes M001–M101.

## Organização sugerida

Manter a organização atual sempre que já houver estrutura equivalente. Criar apenas o que faltar:

```
Assets/
  Art/
    ThirdParty/
      KayKit/
        DungeonPack/
        RPGToolsBits/
        ForestNaturePack/
        RELATORIO_INTEGRACAO.md
  Prefabs/
    Dungeon/
      Structures/
      Decoration/
      Traps/
      Rooms/
    Items/
    Vegetation/
  Scripts/
    Dungeon/
      UI/
      Catalog/
```

Não mover os ZIPs originais sem necessidade. Não apagar arquivos duplicados ou originais durante a primeira integração.

## Critérios de conclusão

- Inventário real dos três pacotes com caminhos dos arquivos encontrados.
- Relatório de assets ignorados e motivo.
- Catálogo preenchido apenas com prefabs realmente existentes.
- Menu VR navegável e conectado ao sistema de construção.
- Seleção, preview, rotação, confirmação, cancelamento e remoção testados.
- Nenhum erro de compilação novo.
- Cena original e sistema de monstros preservados.
- Instruções de teste manual no headset e no Editor.
