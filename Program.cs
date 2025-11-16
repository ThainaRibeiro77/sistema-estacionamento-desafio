using sistema_estacionamento_desafio.models;

// Cadastrando preços
Console.WriteLine("---------Bem vindo ao Estacionamento!---------");
Console.Write("Digite o preço base para estacionar: ");
decimal precoBase = Convert.ToDecimal(Console.ReadLine());
Console.Write("Digite o preço por hora: ");
decimal precoHora = Convert.ToDecimal(Console.ReadLine());

//Instanciando a classe estacionamento
Estacionamento parking = new Estacionamento();


// Menu
bool showMenu = true;

while (showMenu)
{
Console.Clear();
Console.WriteLine("---------------Opções---------------");
Console.WriteLine("[1] Cadastrar Veículo");
Console.WriteLine("[2] Remover Veículo Estacionado");
Console.WriteLine("[3] Listar Veículos");
Console.WriteLine("[4] Encerrar");
int answer = Convert.ToInt32(Console.ReadLine());

switch (answer)
{
    case 1:
        parking.AddVehicle();
        break;
    case 2:
        parking.RemoveVehicle(precoBase, precoHora);
        break;
    case 3: 
        parking.ShowVehicles();
        break;
    case 4: 
        Console.WriteLine ("Encerrando Programa...");
        showMenu = false;
        break;
    default:
        Console.WriteLine ("Opção Inválida");
        break;
}
}