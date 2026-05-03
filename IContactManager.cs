public interface IContactManager
{
    void AddContact(Contact contact);
    List<Contact> GetAllContacts();

    void SaveToFile();
    void LoadFromFile();
    void Update (string name);
    void Delete(string name);

    
}