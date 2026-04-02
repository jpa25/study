using System;
using System.Collections.Generic;
class Cavalo
{
    public string nome;
    private int velocidade = 40;

    public void Treinar(int novaVelocidade = 5)
    {
        velocidade += novaVelocidade;
        Console.WriteLine(nome + " treinou e aumentou sua velocidade para " + velocidade + " km/h!");
    }
    public void Galopar()
    {
        Console.WriteLine(nome + " está galopando a uma velocidade de " + velocidade + " km/h!");
    }
}

class Program
{
    static void Main()
    {
        string nomeDoCavalo = "Relâmpago";
        string[] tiposDeMunicao = { "Balas Comum", "Balas Perfurantes", "Balas Explosivas", "Balas de Fogo" };
        int quantidadeDeBalasNoTambor = 6;
        int balasNoBolso = 12;
        int carteiraDeDolares = 15;
        float durabilidadeDoAcampamento = 75.5f;
        bool procuradoPelaLei = true;

        List<string> itensColetados = new List<string>();
        itensColetados.Add("Ervas Medicinais");
        itensColetados.Add("Pele de Urso");
        itensColetados.Add("Garrafa de Whisky");
        itensColetados.Add("Ferramentas de Caça");

        Console.WriteLine("Bem-vindo ao mundo do Velho Oeste! Prepare-se para uma aventura emocionante cheia de desafios e perigos.\n");

        Console.WriteLine("Você foi roubado por bandidos e perdeu parte de seus pertences. Agora, você precisa se recuperar e se preparar para enfrentar os desafios que virão.\n");
        itensColetados.Remove("Ferramentas de Caça");
        Console.WriteLine("Após o roubo, você perdeu suas ferramentas de caça. Agora, você precisa encontrar uma maneira de sobreviver sem elas.\n");

        for (int i = 0; i < itensColetados.Count; i++)
        {
            Console.WriteLine("Item " + (i + 1) + ": " + itensColetados[i]);
        }

        Cavalo cavalo = new Cavalo();
        cavalo.nome = nomeDoCavalo;
        cavalo.Treinar();
        cavalo.Galopar();

        Console.WriteLine("Nome do Cavalo: " + nomeDoCavalo);
        Console.WriteLine("\nQuantidade de Balas no Tambor: " + quantidadeDeBalasNoTambor);
        Console.WriteLine("\nDurabilidade do Acampamento: " + durabilidadeDoAcampamento);
        Console.WriteLine("\nProcurado pela Lei: " + procuradoPelaLei);
        Console.WriteLine("\nVocê encontra um inimigo! Você decide atirar.\n");

        if (quantidadeDeBalasNoTambor > 0)
        {
            quantidadeDeBalasNoTambor--;
            Console.WriteLine("BANG! Disparo efetuado com sucesso." + " Balas restantes: " + quantidadeDeBalasNoTambor);
        }
        else
        {
            Console.WriteLine("O tambor está vazio! Recarregue antes de atirar.");
            Console.WriteLine("Você tem " + balasNoBolso + " balas no bolso.");
            Console.WriteLine("\nRecarregando...");

            while (quantidadeDeBalasNoTambor < 6 && balasNoBolso > 0)
            {
                quantidadeDeBalasNoTambor++;
                balasNoBolso--;
                Console.WriteLine("Recarregando... Balas restantes no bolso: \n" + balasNoBolso);
            }
            Console.WriteLine("Recarregamento concluído. Balas no tambor: " + quantidadeDeBalasNoTambor);
            Console.WriteLine("\nTambor cheio! Pronto para o duelo!\n");

        }

        Console.WriteLine("Após o duelo, você decide descansar no acampamento para recuperar sua saúde.\n");

        DescansarNoAcampamento(4);
        DescansarNoAcampamento(8);
        FabricarMunicao(5);

        int lucroDaCAca = VenderPeles(10, 3);

        carteiraDeDolares = carteiraDeDolares + lucroDaCAca;
        Console.WriteLine("Agora você tem um total de " + carteiraDeDolares + " dólares em sua carteira.\n");


        Console.WriteLine("Abrindo o inventário de armas...");

        Console.WriteLine("Você escolheu a municação " + tiposDeMunicao[1] + " para usar em seu próximo confronto.\n");
        Console.WriteLine("\nVocê encontrou munição de rifles!");
        tiposDeMunicao[0] = "Balas de Rifle";
        Console.WriteLine("Agora você tem " + tiposDeMunicao[0] + " em seu inventário de munição.\n");

        Console.WriteLine("Checando a bandoleira de muniçoes...");

        for (int i = 0; i < tiposDeMunicao.Length; i++)
        {
            Console.WriteLine("Slot " + (i + 1) + ": " + tiposDeMunicao[i]);
        }

    }
    static void DescansarNoAcampamento(int horasDeSono)
    {
        int curaRecebida = horasDeSono * 15;

        Console.WriteLine("Você descansou por " + horasDeSono + " horas e recuperou " + curaRecebida + " de HP.\n");

        Console.WriteLine("Você se sente mais forte e pronto para enfrentar novos desafios!\n");
        Console.WriteLine("Você decide explorar a região em busca de tesouros escondidos e aventuras emocionantes.\n");
        Console.WriteLine("Enquanto explora, você encontrou uma bancada de criação de itens! Você pode criar um item usando os recursos que coletou durante suas aventuras.\n");


    }

    static void FabricarMunicao(int quanntidadeDePolvora)
    {
        int balasCriadas = quanntidadeDePolvora * 3;
        Console.WriteLine("Você usou " + quanntidadeDePolvora + " unidades de pólvora para criar " + balasCriadas + " balas.\n");
        Console.WriteLine("Agora você tem mais balas para enfrentar os desafios que virão!\n");
    }

    static int VenderPeles(int quantidadeDePeles, int precoPorPele)
    {
        int dinheiroGanho = quantidadeDePeles * precoPorPele;
        return dinheiroGanho;
    }

}
