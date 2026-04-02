# 🤠 Wild West Text Adventure - C# Console

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)

## 📖 Sobre o Projeto
Este é um jogo de simulação em modo texto (Console Application) ambientado no Velho Oeste. O projeto foi desenvolvido como um laboratório prático para consolidar os fundamentos da linguagem **C#** e da **Lógica de Programação Estruturada e Orientada a Objetos (POO)**, servindo como base preparatória para o desenvolvimento de jogos na **Unity Engine**.

O sistema simula mecânicas clássicas de RPGs de ação e jogos de sobrevivência, gerenciando recursos, inventário e estados do jogador.

## ⚙️ Mecânicas e Conceitos Aplicados

O código foi construído etapa por etapa para aplicar conceitos vitais da programação de jogos:

* **Gerenciamento de Estado (Variáveis e Tipos):** Controle de munição, durabilidade de acampamento (float), dinheiro e status de procurado (booleano).
* **Tomada de Decisão (Estruturas Condicionais):** Lógica de disparo verificando se o tambor da arma possui munição (`if/else`).
* **Game Loop e Repetição (While / For):** * Uso de `while` para a mecânica de recarregamento bala por bala (consumindo do inventário).
    * Uso de `for` para iterar e exibir os itens do inventário.
* **Modularidade (Métodos):** Funções dedicadas para ações do jogador, como `DescansarNoAcampamento` (void), `FabricarMunicao` (void) e `VenderPeles` (com `return` para cálculo de economia).
* **Sistemas de Inventário (Arrays e Lists):**
    * **Array (`string[]`):** Simulando uma bandoleira com compartimentos fixos para troca de tipos de balas.
    * **List (`List<string>`):** Simulando uma mochila de saques dinâmica, utilizando `.Add()` para loot e `.Remove()` para itens perdidos.
* **Orientação a Objetos (POO):** * Criação da Classe `Cavalo` como uma entidade independente.
    * **Encapsulamento (`private`):** A velocidade do cavalo é protegida, podendo ser alterada apenas através do método seguro `Treinar()`.

## 🚀 Como Executar

1. Certifique-se de ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado em sua máquina.
2. Clone este repositório:
   ```bash
   git clone [https://github.com/SEU_USUARIO/NOME_DO_REPOSITORIO.git](https://github.com/SEU_USUARIO/NOME_DO_REPOSITORIO.git)
   ```
3. Navegue até a pasta do projeto e execute pelo terminal:
    ```bash
    dotnet run
    ```

# 👨‍💻 Autor

**João Paulo Melo Amorim**

Estudante de Análise e Desenvolvimento de Sistemas (ADS) e Desenvolvedor de Jogos em formação.