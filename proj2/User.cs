namespace proj2

{
    using System.Linq;
    public class User
    {
        private static int Counter = 1000;
        public int Id { get; private set; }
        public List <Permission> Permissions { get;  set; } = new List<Permission>();

        private string _Name { get; set; }
        public string Name

        {
            get
            {
                return _Name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    _Name = "Invalid name";
                }
                else
                {
                    _Name = value;
                }
            }
        }
        private string _PhoneNumber { get; set; }
        public string PhoneNumber
        {
            get
            {
                return _PhoneNumber;
            }
            set
            {
                if (value.Length == 10 && value != null)
                {
                    _PhoneNumber = value;
                }
                else
                {
                    _PhoneNumber = "Invalid Number";
                }
            }
        }
        private string _Email { get; set; }
        public string Email
        {
            get
            {
                return _Email;
            }
            set
            {
                _Email = (value != null && value.Contains("@") && value.Contains(".")) ? value : "invalid email";
            }
        }
        public User()
        {
            Id = Counter++;

        }

        public virtual string ShowInfo()
        {
            string permText;

            if (Permissions == null || Permissions.Count == 0)
            {
                permText = "No permissions";
            }
            else
            {
                permText = string.Join(", ", Permissions.Select(p => p.Name + $" ({p.PermEnum})"));
            }

            return $"Id: {Id} | Name: {Name} | Phone Number: {PhoneNumber} | Email: {Email} | Permissions: {permText}";
        }
    }
}

