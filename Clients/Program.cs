using Clients.BLL;
using Clients.DLL;
using Clients.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Clients
{
    class Program
    {
        static void Main()
        {
            var options = new DbContextOptionsBuilder<ClientsContext>()
                .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Clients;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False")
                .Options;

            using var context = new ClientsContext(options);

            var clientService = new ClientService(context);


            clientMenu clientsMenu = new clientMenu();
           clientsMenu.Start();
        }
    }
}