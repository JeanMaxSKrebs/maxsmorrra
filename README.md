# MAXSMORRA

Projeto Unity VR para Meta Quest, com construção de masmorras e uma coleção progressiva de monstros.

## Estado atual

- Base Unity e XR Interaction Toolkit configuradas.
- Flow principal: `00_Introduction` -> `01_MainMenu` -> `02_DungeonBuilder`.
- Construção modular em `Assets/Scripts/Dungeon/`.
- Sistema de catálogo e progresso em `Assets/Monsters/Data/`.
- Lotes M001-M030 registrados no catálogo; os dados existem no gerador legado.
- Lote M051-M060 preparado no gerador, mas ainda não confirmado como criado em disco.
- A última tentativa em modo batch iniciou o Unity, mas terminou sem registrar a mensagem `[MAXSMORRA] Lote M051-M060 gerado` nem criar prefabs/dados para M051-M060.
- Nenhum `.apk`, `.aab` ou `.exe` deve ser considerado pronto até o build ser concluído no Unity.
- Nenhum spritesheet original foi encontrado no workspace. Os monstros adicionados até agora são designs originais.

## Estrutura principal

- `Assets/Scenes/`: cenas do jogo.
- `Assets/Scripts/`: fluxo geral e componentes de gameplay.
- `Assets/Scripts/Dungeon/`: grade, preview, itens e controle de construção.
- `Assets/Prefabs/`: prefabs de interface e masmorra.
- `Assets/Monsters/`: dados, scripts, materiais, modelos e prefabs dos monstros.
- `Assets/Editor/`: instalador, geradores de lote e pipeline de builds.
- `.github/agents/`: agentes especializados por lote de monstros.

## Abrir no Unity

1. Abra o projeto no Unity Hub com a versão Unity 6000.6.9f1 usada pelo projeto.
2. Aguarde a compilação e a importação dos assets.
3. Execute `MAXSMORRA > INSTALAR PROJETO AUTOMATICAMENTE`.
4. Abra `Assets/Scenes/SampleScene.unity` se o instalador ainda não tiver criado as três cenas.

O arquivo original do instalador foi preservado como `Assets/Editor/MAXSMORRAInstaller.cs.txt`. A cópia compilável está em `Assets/Editor/MAXSMORRAInstaller.cs`.

## Gerar monstros

No menu do Unity, use os comandos em `MAXSMORRRA > Gerar Monstros M...`.

Os lotes disponíveis atualmente começam em M021-M030 e incluem preparação para M031-M060. Antes de marcar um monstro como concluído, confira:

- Prefab em `Assets/Monsters/Prefabs/`
- Dados em `Assets/Monsters/Data/`
- Material em `Assets/Monsters/Materials/`
- Collider, pivot e escala VR
- Registro em `MonsterCatalog.json` e `MonsterCreationProgress.json`

Não duplique IDs nem marque evoluções sem sprites ou referências confirmadas.

## Gerar builds

No menu `MAXSMORRRA > Build`:

- `Windows EXE`: gera `Builds/Windows/MAXSMORRA.exe`.
- `Meta Quest APK`: gera `Builds/Android/MAXSMORRA.apk` para ARM64.

A cena ativa precisa estar registrada em `EditorBuildSettings`. Abra o Unity Editor real para executar o build: os modos batch podem falhar por bloqueio de processo ou licenciamento.

## APK para Meta Quest

O APK atual está publicado diretamente na branch `main`:

- [Baixar MAXSMORRA.apk](https://raw.githubusercontent.com/JeanMaxSKrebs/maxsmorrra/main/Builds/Android/MAXSMORRA.apk)
- Versão no Git: commit `3c46d46`
- Tamanho: 96.658 MB
- Não existe uma tag/release separada; o arquivo é versionado em `main`.

Para instalar manualmente no Quest:

1. Gere o APK Android pelo menu de build.
2. Habilite Developer Mode no dispositivo.
3. Instale com SideQuest/ADB:

```bash
adb install -r Builds/Android/MAXSMORRA.apk
```

Abra o app na biblioteca do Quest em `Aplicativos não reconhecidos` ou `Desconhecidos`.

## Pendências verificadas

- Monstros M031-M101: ainda não foram gerados com prefabs, dados, materiais e colliders reais.
- Próximo lote: M051-M060 está preparado no gerador, mas não existe em disco e não foi confirmado no catálogo/progresso.
- Lotes seguintes: M061-M070, M071-M080, M081-M090 e M091-M101 ainda dependem de execução no Unity.
- Spritesheets/referências visuais: nenhum PNG, JPG, TGA, BMP, WEBP, PSD, ASE ou ASEPRITE foi confirmado no workspace.
- Cenas 00, 01 e 02: precisam ser criadas ou validadas no Unity com o XR Origin existente.
- Menu VR: precisa de integração, ray interactors, categorias, miniaturas, seleção e navegação reais.
- KayKit: os três pacotes estão extraídos, mas prefabs, classificações e integração na cena ainda não foram validados no Unity.
- Construção VR: validar preview, encaixe na grade, rotação, construção e remoção em runtime.
- Builds: nenhum `.apk`, `.aab` ou `.exe` foi validado como executável/publicado.
- Git: os assets locais não acompanhados ainda precisam de staging após a geração real; não devem ser publicados automaticamente sem revisão.

## Próxima ação concreta

Abrir o projeto no Unity Editor 6000.6.9f1, encerrar instâncias duplicadas e executar `MAXSMORRA > Gerar Monstros M051-M060`. Depois conferir M051-M060 em `Assets/Monsters/`, atualizar os arquivos JSON e continuar pelos lotes M061-M070 até M091-M101.
