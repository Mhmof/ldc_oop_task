namespace E_commerce_project.models.classes
{
    public abstract class User
    {
        private string name;
        private string email;

        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }

        public User(string name, string email)
        {
            this.name = name;
            this.email = email;
        }

        public abstract void DisplayUserType();
    }
}
