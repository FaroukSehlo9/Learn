namespace Learn.Api
{
    public class AttachmentOption
    {
        public string allowedExtensions { get; set; }
        public int MaxFileSizeInMegaBytes { get; set; }
        public bool EnableCompression { get; set; }
    }
}
