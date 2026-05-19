public interface IContactManager

{
    Contact CreateContact();
    void AddContact(Contact contact);
    List<Contact> GetAllContacts();

    void SaveToFile();
    void LoadFromFile();

    void Update(string name);
    void Delete(string name);

    void AddBulkContacts(List<Contact> newContacts);
    Contact ViewContactById(int id);

    void UpdateById(int id);

    void DeleteById(int id);



}