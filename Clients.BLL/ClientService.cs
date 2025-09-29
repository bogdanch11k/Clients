using Clients.DLL;
using Clients.BLL;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clients.DLL.Entities;

namespace Clients.BLL
{
    public class ClientService
    {
        private readonly ClientsContext _context;

        public ClientService(ClientsContext context)
        {
            _context = context;
        }

        public void AddClient(ClientModel model)
        {
            var client = new Client
            {
                Name = model.Name,
                Age = model.Age,
                Address = model.Address
            };

            _context.Clients.Add(client);
            _context.SaveChanges();
        }

        public List<ClientModel> GetAllClients()
        {
            return _context.Clients
                           .Select(c => new ClientModel
                           {
                               Id = c.Id,
                               Name = c.Name,
                               Age = c.Age,
                               Address = c.Address
                           })
                           .ToList();
        }

        public List<ClientModel> GetClientsByName(string name)
        {
            return _context.Clients
                           .Where(c => c.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase))
                           .Select(c => new ClientModel
                           {
                               Id = c.Id,
                               Name = c.Name,
                               Age = c.Age,
                               Address = c.Address
                           })
                           .ToList();
        }
    }
}
