using System.Collections.ObjectModel;
using System.Linq;
using PhoneBookApp.Data;
using PhoneBookApp.Models;

namespace PhoneBookApp.ViewModels
{
    public class ContactsListViewModel
    {
        private readonly AppDbContext _context;
        public ObservableCollection<Contact> Contacts { get; set; }

        public ContactsListViewModel(AppDbContext context)
        {
            _context = context;
            Contacts = new ObservableCollection<Contact>(_context.Contacts.ToList());
        }
    }
}