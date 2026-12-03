# Diagnostico VR — primeiro teste no Meta Quest

Data: 2026-12-02
Branch: main

## Evidencias verificadas no repositorio

- `ProjectSettings/EditorBuildSettings.asset` inicia corretamente em `00_Introduction`, depois `01_MainMenu` e `02_DungeonBuilder`.
- `02_DungeonBuilder.unity` e `01_MainMenu.unity` continham elementos da cena de demonstracao do XR Interaction Toolkit, incluindo `CoachingCardRoot`, `Interactables`, `Environment`, `Card 1..7`, affordances e objetos de UI/tutorial.
- O `MAXSMORRASetupAndBuild.PrepareGameScene()` apenas adicionava `DungeonBuilderManager`; nao limpava o ambiente de demonstracao. Por isso a casa/cenario de tutorial continuava presente.
- O menu possui objetos uGUI `Button` reais (JOGAR, COMO JOGAR, SAIR e VOLTAR). A arte de fundo e uma imagem, mas os botoes sao objetos separados.
- A cena do menu recebe `MAXSMORRAVRMenuPointer` no preparo de build. A implementacao anterior lia somente o controle direito e dependia de uma combinacao especifica de leitura do gatilho.

## Correcoes preparadas neste commit

1. `MAXSMORRASetupAndBuild.cs`
   - Limpa raizes conhecidas do ambiente/tutorial de demonstracao nas cenas de introducao, menu e Dungeon Builder.
   - Preserva XR Origin, EventSystem, luzes e objetos de locomocao/Teleport Area.
   - Cria um piso-base com collider no Dungeon Builder, sem substituir o XR Origin.
   - Continua garantindo camera principal, ponteiro de menu, DungeonBuilderManager e ordem das tres cenas.

2. `MAXSMORRAVRMenuPointer.cs`
   - Lê pose e gatilho dos controles direito e esquerdo.
   - Aceita gatilho digital, eixo analogico e botao primario como acionamento.
   - Desenha um raio por controle e aciona o Button uGUI atingido pelo GraphicRaycaster.
   - Registra no Console o botao acionado para facilitar diagnostico.

## Limites da validacao

Este commit foi criado diretamente no GitHub. Nao foi possivel executar o Unity Editor, compilar o projeto, inspecionar a hierarquia em runtime nem testar o APK no headset neste ambiente. As correcoes serao aplicadas as cenas quando o projeto for aberto no Unity e o comando `MAXSMORRA > Preparar projeto e gerar APK Quest` for executado.

## Teste obrigatorio no Unity/Quest

1. Abrir o projeto e aguardar a compilacao dos scripts.
2. Executar `MAXSMORRA > Preparar projeto e gerar APK Quest`.
3. Conferir se a introducao e o menu nao exibem mais o ambiente/tutorial do template.
4. No headset, apontar o controle direito e esquerdo para JOGAR, COMO JOGAR e SAIR e apertar o gatilho.
5. Entrar no Dungeon Builder e confirmar piso, locomocao e ausencia da casa/tutorial.
6. Se algum elemento do ambiente antigo permanecer, registrar seu nome na Hierarchy para remover somente o objeto correto, sem tocar no XR Origin.
