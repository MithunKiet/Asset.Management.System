namespace AMS.Model.Settings
{
    public class AssetVerificationSettings
    {
        public int OpenDayOfMonth { get; set; } = 5;
        public int VerificationWindowDays { get; set; } = 5;
        public int ReminderDaysBeforeDue { get; set; } = 2;
        public int ReminderHour24 { get; set; } = 9;
        public string ReminderCron { get; set; } = "0 9 * * *";
    }
}
