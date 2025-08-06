namespace Pokok.EmailProcessor.Infrastructure.Configurations
{
    public class AwsSesOptions
    {
        public const string SectionName = "AwsSes";

        public string AccessKey { get; set; } = default!;
        public string SecretKey { get; set; } = default!;
        public string Region { get; set; } = "us-east-1";
        public string SenderEmail { get; set; } = default!;
    }
}
