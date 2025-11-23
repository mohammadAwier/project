namespace proj2
{
    public class PersonUser : User
    {
        public DateTime BirthDate { get; set; }
        private int _Age { get; set; }
        public int Age
        {
            get
            {
                return _Age;
            }
            set
            {
                _Age = DateTime.Now.Year - BirthDate.Year;
            }
        }
        public Status Status { get; set; }
        
        public enum PermissionEnum
        {
            Hold,
                Nothold
        }
        public void AddPermission(Permission permission)
        {
            Permissions.Add(permission);                    // ✅ use base.Permissions
        }

        public void AddPermissions(List<Permission> permissions)
        {
            Permissions.AddRange(permissions);             
        }

        public void RemovePermission(Permission permission)
        {
            Permissions.Remove(permission);                
        }
        public void HoldPermission(Permission permission)
        {
            permission.PermEnum = PermissionEnum.Hold;
        }
        public override string ShowInfo()
        {
            return base.ShowInfo() + $"| Birth Date: {BirthDate} | AGE: {Age} | Status: {Status} ";
        }
    }

    public enum Status
    {
        Married,
        Single
    }
}
