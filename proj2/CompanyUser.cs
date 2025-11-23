namespace proj2
{
    public class CompanyUser : User
    {
        public string UnifiedNumber { get; set; }
        public bool IsExpired { get; set; }
        public DateTime ExpiryDate { get; set; }
        public void AddPermission(Permission permission)
        {
            Permissions.Add(permission);                        
        }

        public void AddPermission(List<Permission> permissions)
        {
            foreach (var permission in permissions)
            {
                Permissions.Add(permission);                    // ✅ add to base.Permissions
            }
        }

        public void HoldPermission(Permission Permission)
        {
            Permission.PermEnum = PersonUser.PermissionEnum.Hold;
        }

        public override string ShowInfo()
        {
            return base.ShowInfo() + $" | Unified No: {UnifiedNumber} | Expired: {IsExpired}";
        }


    }
}
