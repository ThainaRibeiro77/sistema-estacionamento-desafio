using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sistema_estacionamento_desafio.models
{
    public class Estacionamento
    {
        private List<string> vehicle = new List<string>();
        public void AddVehicle()
        {
            Console.WriteLine("Digite a placa do Veículo:");
            vehicle.Add(Console.ReadLine());
            Console.WriteLine("Veiculo adicionado na lista! Aperte 'enter' para continuar");
            Console.ReadLine();
        }
        public void RemoveVehicle(decimal baseRate, decimal hourlyRate)
        {
            Console.WriteLine("Qual a placa do veículo que você deseja remover?");
            string numberPlate = (Console.ReadLine());

            if (vehicle.Any(x => x.ToUpper() == numberPlate.ToUpper()))
            {
                Console.WriteLine("Quantas horas o veículo ficou estacionado?");
                decimal parkedHours = Convert.ToDecimal(Console.ReadLine());
                decimal finalPrice = baseRate + parkedHours * hourlyRate;
                vehicle.Remove(numberPlate);
                Console.WriteLine($"O veículo com a placa {numberPlate} foi removido! O valor total foi de R${finalPrice}");
                Console.WriteLine("Aperte 'enter' para continuar");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Desculpe, esse veículo não está estacionado aqui. Verifique o número da placa e tente novamente");
                Console.WriteLine("Aperte 'enter' para continuar");
                Console.ReadLine();
            }
        }
        public void ShowVehicles()
        {
            Console.WriteLine("-------------- Lista de veiculos estacionados --------------");

            foreach(string vehiclesList in vehicle)
            {
            Console.WriteLine(vehiclesList);
            };
            
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("Aperte 'enter' para continuar");
            Console.ReadLine();
        }
    }
}