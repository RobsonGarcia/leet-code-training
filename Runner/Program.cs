using LeetCode.Utils;

var desafios = new List<Desafio>
{
    new(1, "Maior Área para Armazenar Água", MaiorAreaArmazenarAgua.Runner.Run),
    new(2, "Valid Mountain Array", ValidMountainArray.Runner.Run),
};

if (args.Length > 0 && int.TryParse(args[0], out var numeroArg))
{
    ExecutarPorNumero(numeroArg);
    return;
}

ConsoleStepPrinter.Title("LeetCode - Menu de Desafios");
ExibirMenu();

Console.Write("\nEscolha um desafio pelo número: ");
if (int.TryParse(Console.ReadLine(), out var escolha))
{
    ExecutarPorNumero(escolha);
}
else
{
    Console.WriteLine("Entrada inválida.");
}

void ExibirMenu()
{
    Console.WriteLine();
    foreach (var desafio in desafios)
    {
        Console.WriteLine($"{desafio.Numero:000} - {desafio.Nome}");
    }
}

void ExecutarPorNumero(int numero)
{
    var desafio = desafios.Find(d => d.Numero == numero);
    if (desafio is null)
    {
        Console.WriteLine($"Desafio {numero:000} não encontrado.");
        return;
    }

    desafio.Executar();
}

record Desafio(int Numero, string Nome, Action Executar);
