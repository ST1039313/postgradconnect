namespace AuthDemo.Models
{
    public class UserProfileViewModel
    {
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public string SelectedLanguage { get; set; } = "";
        public List<string> AvailableLanguages { get; set; } = new() { "English", "isiZulu", "Afrikaans" };
    }
}
