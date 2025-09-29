using Clients.BLL;
using Clients.Models.Add;

namespace Clients.Models
{
    public class addMenu
    {
        private string _tempName;
        private int _tempAge;
        private string _tempAddress;
        
        private readonly ClientService _clientService;

        public addMenu(ClientService clientService)
        {
            _clientService = clientService ?? throw new ArgumentNullException(nameof(clientService));
        }

        bool isTrue = true;
        public void Start() 
        {

            while (isTrue)
            {
                string prompt = $"Add Client:\n\nCurrent data:\nName: {_tempName}\nAge: {_tempAge}\nAddress: {_tempAddress}\n";
                string[] options = { "Enter Name", "Enter Age", "Enter Address", "Save Changes", "Exit to main menu" };
                addMenuRun runAddMenu = new addMenuRun(prompt, options);
                int selectedIndex = runAddMenu.RunAdd();

                    Console.WriteLine(" ");
                switch (selectedIndex)
                {
                    case 0:
                        enterName();
                        break;
                    case 1:
                        enterAge();
                        break;
                    case 2:
                        enterAddress();
                        break;
                    case 3:
                        saveChanges();
                        break;
                    case 4:
                        exitMain();
                        break;
                }
            }
        }
        private void enterName()
        {
            Console.Write("Enter Name: ");
            _tempName = Console.ReadLine();
            Console.Clear();

        }
        private void enterAge()
        {
            Console.Write("Enter Age: ");
            _tempAge = Convert.ToInt16(Console.ReadLine());
            Console.Clear();
        }
        private void enterAddress()
        {
            Console.Write("Enter Address: ");
            _tempAddress = Console.ReadLine();
            Console.Clear();
        }
        private void saveChanges()
        {
            var client = new ClientModel
            {
                Name = _tempName,
                Age = _tempAge,
                Address = _tempAddress
            };

            _clientService.AddClient(client);


            Console.WriteLine("Client Added\nPress any key to exit");
            Console.ReadKey();
        }
        private void exitMain()
        {
            clientMenu clientsMenu = new clientMenu();
           clientsMenu.Start();
        }
    }
}

