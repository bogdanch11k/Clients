using Clients.BLL;
using Clients.BLL.Model;
using Clients.DLL;
using Clients.Models.Add;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Models
{
    public class clientMenu
    {
        public void Start()
        {
            ClientsContext context = new ClientsContext();
            context.Database.EnsureCreated();
            ClientService clientService = new ClientService(context);
            ClientViewer viewer = new ClientViewer(clientService);

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                string prompt = "Welcome to Clients Base";
                string[] options = { "Add Client", "Get All Clients", "Get Client by Name", "Exit" };
                Menu mainMenu = new Menu(prompt, options);
                int selectedIndex = mainMenu.RunMain();

                switch (selectedIndex)
                {
                    case 0:
                        addClientChoice(clientService);
                        break;
                    case 1:
                        viewer.ShowAllClients();
                        break;
                    case 2:
                        viewer.ShowClientByName();
                        break;
                    case 3:
                        isRunning = false;
                        break;
                }
            }
        }

        private void addClientChoice(ClientService clientService)
        {
            addMenu addnewMenu = new addMenu(clientService);
            addnewMenu.Start();
        }
    }
}
