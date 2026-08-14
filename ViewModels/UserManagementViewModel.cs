namespace AuthSystem.ViewModels
{
    public class UserManagementViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string CurrentRole { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public List<string> AvailableRoles { get; set; } = new();
    }
}
