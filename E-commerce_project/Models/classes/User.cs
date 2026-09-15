namespace E_commerce_project.models.classes
{
    public abstract class User
    {
        public System.Guid Id { get; set; }
        private string name;
        private string email;

        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }

        public User(string name, string email)
        {
            Id = System.Guid.NewGuid();
            this.name = name;
            this.email = email;
        }

        public abstract void DisplayUserType();
    }
}
