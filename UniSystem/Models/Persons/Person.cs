namespace UniSystem.Models.Persons
{
    public abstract class Person
    {
        public string Id { get; protected set; }
        public string Name { get; protected set; }
        public string Email { get; protected set; }

        protected Person(string id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }
        public virtual string GetInfo()
        {
            return $"{Name} (ID: {Id}, Email: {Email})";
    
        }
    }
}
