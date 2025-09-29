using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clients;

namespace Clients.BLL.Model
{
    public class ClientViewer
    {
        private readonly ClientService _clientService;

        public ClientViewer(ClientService clientService)
        {
            _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));
        }
        public void ShowAllClients()
        {
            var clients = _clientService.GetAllClients();

            Console.Clear();
            Console.WriteLine("=== All Clients ===\n");

            if (clients.Count == 0)
            {
                Console.WriteLine("No clients found.\n");
            }
            else
            {
                foreach (var client in clients)
                {
                    PrintClient(client);
                }
            }

            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey();
        }
        public void ShowClientByName()
        {
            Console.Clear();
            Console.Write("Enter client name: ");
            string name = Console.ReadLine();

            var clients = _clientService.GetAllClients()
                                        .Where(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                                        .ToList();

            Console.WriteLine($"\n=== Clients with name: {name} ===\n");

            if (clients.Count == 0)
            {
                Console.WriteLine("No clients found.\n");
            }
            else
            {
                foreach (var client in clients)
                {
                    PrintClient(client);
                }
            }

            Console.WriteLine("Press any key to return to main menu...");
            Console.ReadKey();

        }



        private void PrintClient(ClientModel client)
        {
            //Console.WriteLine($"Id: {client.Id}");
            Console.WriteLine($"Name: {client.Name}");
            Console.WriteLine($"Age: {client.Age}");
            Console.WriteLine($"Address: {client.Address}");
            Console.WriteLine("----------------------");
        }
    }
}
