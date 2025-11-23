using static proj2.PersonUser;

namespace proj2
{
    public class Permission
    {
        private static int Counter = 1000;
        public int Id { get; private set; }
        public string Name { get; private set; }
        public bool IsHold => PermEnum == PermissionEnum.Hold;
        public PermissionEnum PermEnum { get; set; }

        public Permission(string name)
        {
            Id = Counter++;
            Name = name;
            PermEnum = PermissionEnum.Nothold;
        }

        public override string ToString()
        {
            return $"{Name} ({PermEnum})";
        }
    }
}
