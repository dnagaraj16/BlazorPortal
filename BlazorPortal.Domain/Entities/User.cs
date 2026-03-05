namespace BlazorPortal.Domain.Entities
{
    
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string CurrentRole { get; set; } = "User";
    }

}
