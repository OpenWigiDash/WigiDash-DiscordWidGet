# Discord para o WigiDash (OpenWigiDashManager)

Plugin com 15 widgets que controlam o Discord aberto no PC a partir do painel WigiDash da G.SKILL, no
[OpenWigiDashManager](https://github.com/OpenWigiDash/OpenWigiDashManager) (.NET 10).

A tentativa antiga em net472, que parou no erro 4001 do WebSocket, ficou guardada na branch
[`legacy-net472`](https://github.com/OpenWigiDash/WigiDash-DiscordWidGet/tree/legacy-net472).

## Widgets

| Widget | O que faz |
| --- | --- |
| Mute | Liga e desliga o microfone; vermelho quando mutado |
| Deafen | Liga e desliga o áudio (ensurdecer) |
| Push to Talk | Segurar abre o microfone; soltar muta |
| Push to Mute | Segurar muta; soltar volta como estava |
| Voice Input Mode | Alterna entre detecção de voz e push to talk |
| Voice Channel | Entra e sai de um canal de voz; mostra quantos estão na call |
| Text Channel | Abre um canal de texto |
| Set Audio Device | Troca o microfone e/ou a saída |
| Audio Device Toggle | Alterna o microfone e/ou a saída entre duas combinações (A e B), cada uma com o seu ícone da biblioteca do SDK |
| Volume Control | Volume de entrada ou saída (esquerda abaixa e direita aumenta) |
| User Volume Control | Volume ou mute local de alguém da call |
| Soundboard | Toca um som do soundboard |
| Notifications | Conta as notificações; abre, limpa ou passa por elas |
| Server Stats | Membros online e total de um servidor; um toque abre a tela cheia com quem está online |
| Video Toggle | Liga e desliga a câmera |
| Stream Toggle | Liga e desliga a transmissão de tela |

Os botões de um toque (mute, entrar num canal, trocar dispositivo) aceitam do Mini ao Wide; Voice Channel e Notifications também têm o Large, com a grade de avatares com nome e a lista das últimas notificações. Todos usam uma conexão só com o Discord.

## Quem está online (Server Stats em tela cheia)

Tocar no Server Stats abre a tela inteira com quem está online no servidor: avatar, bolinha de status (online,
ausente, não perturbe), nome e o canal de voz ou o jogo de cada um. Quem está em call vem primeiro. Com mais gente
do que cabe, deslize para o lado para trocar de página; um toque (ou deslizar para baixo) fecha.

A lista vem do widget público do servidor (`guilds/{id}/widget.json`), porque nem o RPC nem o login OAuth dão a
lista de membros. Um admin do servidor precisa ligar em **Configurações do servidor > Widget > Ativar widget do
servidor**; desligado, a tela avisa. Limites do Discord: até uns 100 online na lista, sem os invisíveis e com o
nome de exibição (não o apelido do servidor).

## Como fala com o Discord

Pelo named pipe local `\\.\pipe\discord-ipc-N`, o mesmo transporte do plugin do Discord da Elgato. O pipe usa
o protocolo RPC do Discord e, ao contrário do WebSocket na porta 6463, não exige Origin aprovada.

O login não usa backend nem client_secret:

1. `AUTHORIZE` pelo pipe com PKCE (S256). O Discord mostra um popup e você clica em Autorizar.
2. O código é trocado em `oauth2/token` com o `code_verifier`.
3. `AUTHENTICATE` com o token. O refresh é automático.

O token fica criptografado (DPAPI, só o seu usuário do Windows lê) em
`%LOCALAPPDATA%\OpenWigiDash\WidgetData\Discord\account.json`.

## Configuração do app no Discord

O plugin usa um app do [Developer Portal](https://discord.com/developers/applications). O Discord só libera os
scopes `rpc.*` (controle de voz, câmera, notificações) de um app sem aprovação para o dono do app e para as
contas que ele convidar como tester. Por isso cada pessoa usa um app dela:

1. No [Developer Portal](https://discord.com/developers/applications), entre com a conta do Discord que vai usar
   o plugin e clique em **New Application**.
2. Na aba **OAuth2**, ligue **Public Client** e salve.
3. No OpenWigiDash, abra **Loja de plugins > Instalados > Discord > Configurações**, expanda **App do Developer
   Portal**, cole o Client ID e clique em **Salvar e conectar**. O mesmo passo a passo aparece ali, e abre
   sozinho quando o Discord recusa o app (`invalid_scope`).
4. Clique em **Autorizar no Discord** (ou toque no widget) e confirme no popup.

Para deixar outra pessoa usar o seu app: no Developer Portal, abra o app > **App Testers**, convide a conta do
Discord dela e peça para ela aceitar o convite.

### Duas contas do Windows ao mesmo tempo

O canal local do Discord (`\\.\pipe\discord-ipc-0`) vale para a máquina inteira e fica com o Discord que abriu
primeiro. O Discord de uma segunda conta do Windows não cria outro canal, então o plugin dessa conta mostra
"O Discord aberto é de outro usuário do Windows". Para usar na segunda conta, feche o Discord da primeira
(Sair do Discord, no ícone perto do relógio) e reabra o da segunda.
O Discord só cria o canal ao abrir: se o da segunda conta abriu enquanto o da primeira estava aberto, ele fica sem
canal mesmo depois que o outro fecha. O plugin percebe isso ("O Discord está aberto, mas sem o canal do plugin") e
mostra o botão **Reiniciar o Discord** na página do plugin.

A conta vale para todos os widgets do Discord: fica uma vez só na página do plugin, e a tela de cada widget só
mostra o estado dela e avisa quando falta configurar.

## Requisitos

- Windows 10 ou 11 com o Discord para desktop aberto.
- [OpenWigiDashManager](https://github.com/OpenWigiDash/OpenWigiDashManager) instalado pelo
  `OpenWigiDash-Setup.exe` da [release](https://github.com/OpenWigiDash/OpenWigiDashManager/releases) dele.
  O instalador já traz o .NET 10 que o manager usa.
- O aparelho WigiDash é opcional: sem ele, ligue o **WigiDash virtual** em **Ajustes > Aparelho ativo** do
  manager e use os widgets pela prévia, com o mouse no lugar do dedo.

## Instalação

O plugin é um pacote do nuget.org, `OpenWigiDash.Discord` (tipo `OpenWigiDashPlugin`). A loja
de plugins dentro do manager ([OpenWigiDashManager#47](https://github.com/OpenWigiDash/OpenWigiDashManager/issues/47))
e o `owd plugin` ([#46](https://github.com/OpenWigiDash/OpenWigiDashManager/issues/46)), que vão instalar a
partir de lá, ainda estão planejados. Por enquanto:

1. Baixe o zip da última [release](https://github.com/OpenWigiDash/WigiDash-DiscordWidGet/releases).
2. Feche o manager pela bandeja.
3. Extraia a pasta `DiscordWidget` em `%LOCALAPPDATA%\OpenWigiDash\Widgets\` e abra o manager de novo.

O ícone do pacote (`icon.png`) é o logo do Discord com o selo do OpenWigiDash no canto, o padrão dos plugins
oficiais.

## Publicar uma versão

Crie a tag `v<versão>` (ex.: `v2.0.0-preview.4`, a primeira com o id `OpenWigiDash.Discord`) na `main`. O workflow `release.yml` roda os testes,
publica o pacote no nuget.org por Trusted Publishing e anexa o zip à release do GitHub. Enquanto o SDK for
preview, a versão do plugin também precisa ser preview.

## Desenvolvimento

Precisa do SDK do .NET 10. O contrato dos widgets é o pacote `OpenWigiDash.Sdk` (3.1.0-preview.1);
a referência para autores de plugins é o
[docs/sdk.md](https://github.com/OpenWigiDash/OpenWigiDashManager/blob/main/docs/sdk.md) do OpenWigiDashManager.

```powershell
dotnet test tests/DiscordWidget.Tests     # testes contra um Discord simulado no pipe
.\deploy.ps1 -RestartManager              # build e cópia para a pasta de widgets do usuário
dotnet pack -c Release                    # gera o pacote de plugin (.nupkg)
```

Não precisa do aparelho para desenvolver: com o WigiDash virtual ligado no manager (Ajustes > Aparelho ativo),
o `deploy.ps1 -RestartManager` reabre o manager no tray; abra a janela, adicione os widgets e use "Destacar
prévia", onde o mouse vira toque (clicar dá tap, segurar dá long-press). Os testes também não precisam do Discord aberto.

Para testar contra o SDK local em vez do pacote do nuget.org, compile com `-p:UseLocalOpenWigiSdk=true` e o
repositório OpenWigiDashManager clonado ao lado deste.
