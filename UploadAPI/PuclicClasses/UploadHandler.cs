namespace UploadAPI.PuclicClasses
{
    public class UploadHandler
    {
        public string Upload(IFormFile file)
        {
            //extension
            List<string> validExtensions = new List<string>() { ".jpg", ".png", ".gif"};
            string extention = Path.GetExtension(file.FileName);
            if (!validExtensions.Contains(extention))
            {
                return $"Extension is not valid";
            }
            //file size
            long size = file.Length;
            if (size > (5 * 1024 * 1024))
                return "Maximum size can be 5mb.";
            //name changing
            string fileName = Guid.NewGuid().ToString() + extention;
            string path = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
            FileStream stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
            file.CopyTo(stream);
            stream.Close();

            return fileName;
        }
    }
}
