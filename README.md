# Invasão Zumbi — Chapada Diamantina

<!-- Banner do jogo: descomente a linha abaixo e ajuste o caminho da imagem.
![Banner do jogo Invasão Zumbi](imagens/banner.png)
-->

Jogo 2D de ação e sobrevivência, visto de cima, feito na Unity 6 com C#.

**Prova Prática de Programação de Jogos (2026.2)**

| Item      | Informação                          |
| --------- | ----------------------------------- |
| Aluna     | Maria Clara Santos Ping de Carvalho |
| Engine    | Unity 6                             |
| Linguagem | C#                                  |
| Estilo    | 2D top-down com Tilemap             |

<<<<<<< HEAD
## Sumário
=======
COMO FUNCIONA O JOGO
- Objetivo: atravessar a área rural, eliminar toda a horda final perto do helicóptero e embarcar nele.
- Personagens: Capitão Silva e Capitã Silva (mesmos atributos de vida, velocidade e arma).
- Controles:
  - Movimentação: W, A, S, D ou setas.
  - Ataque: botão esquerdo do mouse (mira no cursor) ou ESPAÇO (atira na direção em que o personagem olha).
  - Menu inicial: 1 / 2 (ou A / D / setas) para escolher o personagem e Enter para iniciar.
  - Fim de jogo: R para reiniciar direto ou Enter para voltar ao menu.
- Vitória e derrota: derrota quando a vida chega a 0; vitória ao eliminar toda a horda final e entrar no helicóptero.
ORGANIZAÇÃO DOS CÓDIGOS (Codigos/)
- Jogador: MovimentoJogador.cs, TiroJogador.cs, VidaJogador.cs
- Inimigos: Zumbi.cs
- Itens: Bala.cs, ItemColetavel.cs, Helicoptero.cs
- Jogo: GerenciadorDoJogo.cs, TelhadoTransparente.cs
- Interface: TelasDoJogo.cs
- Ferramentas: AnimacaoSprites.cs, ConjuntoDeAnimacoes.cs, CameraSegue.cs, Entrada.cs, CriadorDeSprites.cs, Sons.cs
<img width="1679" height="643" alt="image" src="https://github.com/user-attachments/assets/da0eabe7-8a69-4fe0-b6c1-8f612906a945" />
>>>>>>> ba38638c8f196cfa17ae1efc3a033f80729c4fa8

- [Links de entrega](#links-de-entrega)
- [Como funciona o jogo](#como-funciona-o-jogo)
- [Inimigos e itens](#inimigos-e-itens)
- [Como executar](#como-executar)
- [Organização dos códigos](#organização-dos-códigos)
- [Resumo da implementação](#resumo-da-implementação)

## Links de entrega

- [Jogo no Unity Play](https://play.unity.com/en/games/b77e4fd4-175e-416a-b6f9-e74c4c350685/prova-invasao-zumbi-chapada)
- [Vídeo de gameplay no YouTube](https://youtu.be/GB_lX6Vtml8)

## Como funciona o jogo

### Objetivo

Atravessar a área rural, eliminar toda a horda final perto do helicóptero e embarcar nele.

### Personagens

Capitão Silva e Capitã Silva, com os mesmos atributos de vida, velocidade e arma.

### Controles

| Ação                           | Tecla                         |
| ------------------------------ | ----------------------------- |
| Movimentação                   | `W` `A` `S` `D` ou setas      |
| Atirar (mira no cursor)        | Botão esquerdo do mouse       |
| Atirar (direção em que olha)   | `Espaço`                      |
| Escolher personagem (menu)     | `1` / `2`, `A` / `D` ou setas |
| Iniciar o jogo (menu)          | `Enter`                       |
| Reiniciar direto (fim de jogo) | `R`                           |
| Voltar ao menu (fim de jogo)   | `Enter`                       |

### Vitória e derrota

- **Derrota:** a vida do jogador chega a 0.
- **Vitória:** eliminar toda a horda final e entrar no helicóptero.

## Inimigos e itens

### Zumbis

Existem 3 tipos de zumbi, todos controlados pelo mesmo código (`Zumbi.cs`) com valores diferentes. Eles perseguem o jogador ao detectá-lo ou ao levarem um tiro e causam dano por contato.

| Tipo              | Vida | Velocidade | Dano | Pontos | Comportamento                             |
| ----------------- | :--: | :--------: | :--: | :----: | ----------------------------------------- |
| Andarilho         |  3   |    0,9     |  6   |   10   | Lento, aparece em grupos pelo caminho     |
| Turista Infectado |  2   |    1,9     |  8   |   20   | Rápido, corre em direção ao jogador       |
| Trabalhador Rural |  8   |    0,8     |  15  |   50   | Lento e mais resistente, exige mais tiros |

> [!NOTE]
> Para comparação, a velocidade do jogador é 3,4.

### Itens

| Item             | Efeito      | Pontos |
| ---------------- | ----------- | :----: |
| Caixa de munição | +20 balas   |   +5   |
| Kit médico       | +30 de vida |   +5   |

Os itens respeitam os limites máximos: se a munição ou a vida já estiver cheia, o item não é coletado.

## Como executar

**Requisitos**

- Unity 6
- Pacote Input System
- Pack de desenhos *Zombie Rural Isometric Tileset* dentro da pasta `Assets`

**Passo a passo**

1. Copie a pasta `InvasaoZumbi` para dentro de `Assets`.
2. No menu da Unity, clique em **Invasão Zumbi → Montar jogo completo**.
3. Abra a cena `Assets/InvasaoZumbi/Cenas/Fase1` e aperte **Play**.

> [!IMPORTANT]
> Não jogue a `MainScene`: ela é a cena original do pack. A fase do jogo é a `Fase1`.

## Organização dos códigos

Todo o código que roda durante o jogo fica na pasta `Codigos/`. A pasta `Setup/` serve apenas para montar a fase.

```text
Codigos/
├── Jogador/
│   ├── MovimentoJogador.cs     <- movimento nas 4 direções e bloqueio nas bordas
│   ├── TiroJogador.cs          <- disparo, mira e controle de munição
│   └── VidaJogador.cs          <- vida, dano recebido e cura
├── Inimigos/
│   └── Zumbi.cs                <- perseguição, ataque, vida e morte dos zumbis
├── Itens/
│   ├── Bala.cs                 <- movimento e impacto do tiro
│   ├── ItemColetavel.cs        <- caixas de munição e kits médicos
│   └── Helicoptero.cs          <- libera a fuga após derrotar a horda
├── Jogo/
│   ├── GerenciadorDoJogo.cs    <- estados (Menu, Jogando, Fim), pontos, vitória e derrota
│   └── TelhadoTransparente.cs  <- deixa o telhado transparente quando o jogador entra numa casa
├── Interface/
│   └── TelasDoJogo.cs          <- menu inicial, barra de vida/munição (HUD) e tela final
└── Ferramentas/
    ├── AnimacaoSprites.cs      <- troca os quadros de animação conforme a direção
    ├── ConjuntoDeAnimacoes.cs  <- guarda as 4 animações (parado, andando, atacando, morrendo)
    ├── CameraSegue.cs          <- faz a câmera acompanhar o jogador
    ├── Entrada.cs              <- lê teclado e mouse em um único lugar
    ├── CriadorDeSprites.cs     <- desenha por código a bala, a caixa de munição e o kit médico
    └── Sons.cs                 <- gera e toca os efeitos sonoros do jogo
```

## Resumo da implementação

### Mapa e colisão

- Tilemap em camadas: chão, sombras, árvores e paredes, e telhados.
- Colisão com obstáculos sólidos e passagem livre em mato e flores.
- Proteção das bordas do mapa, que impede o jogador de sair da área do jogo.
- Transparência gradual dos telhados ao entrar em uma casa (`TelhadoTransparente.cs`).

### Jogador

- Movimentação em 4 direções, com deslize em paredes (`MovimentoJogador.cs`).
- Disparo com munição limitada e projéteis de 1 de dano (`TiroJogador.cs` e `Bala.cs`).
- Vida com feedback visual de dano (`VidaJogador.cs`).

### Inimigos

- 3 tipos de zumbis com velocidades, resistências e pontuações diferentes (`Zumbi.cs`).
- Perseguição ao detectar o jogador ou ao levar tiro, dano por contato e efeito ao morrer.

### Itens e objetivo final

- Caixas de munição e kits médicos, respeitando os limites máximos (`ItemColetavel.cs`).
- Helicóptero liberado após eliminar toda a horda final (`Helicoptero.cs`).

### Pontuação, interface e som

- Pontos por inimigos eliminados, itens coletados, vitória e vida restante (`GerenciadorDoJogo.cs`).
- Menu inicial, HUD e tela final (`TelasDoJogo.cs`).
- Animações em 8 direções, sprites gerados por código e efeitos sonoros (`AnimacaoSprites.cs`, `CriadorDeSprites.cs` e `Sons.cs`).
