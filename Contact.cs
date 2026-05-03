public class Contact
{
    public string Name { get; set; } 
    public string Phone { get; set; }
    public string Email { get; set; }




    // convert obj to text (for saving)
    public override string ToString()
    {
        return $"{Name},{Phone},{Email}";
    }

    //Convert from text to obj (for loading)
    public static Contact FromString(string line)
    {
        var parts = line.Split(',');
        return new Contact
        {
            Name = parts[0],
            Phone = parts[1],
            Email = parts[2]
        };
    }

}