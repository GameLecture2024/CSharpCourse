// 폴더의 파일 하나를 읽은 결과. 못 읽었으면 Image가 null이고 Error에 이유
record ImageEntry(string FileName, PixelImage? Image, string Error);
 
// 폴더의 .bmp를 이름 순서로 모두 읽는다
static class ImageFolder
{
    public static List<ImageEntry> Load(string folder)
    {
        var entries = new List<ImageEntry>();
        if (!Directory.Exists(folder)) return entries;
        string[] files = Directory.GetFiles(folder, "*.bmp");
        Array.Sort(files, StringComparer.OrdinalIgnoreCase);     // 실행할 때마다 같은 순서
        foreach (string path in files)
        {
            string name = Path.GetFileName(path);
            byte[] bytes = File.ReadAllBytes(path);
            Rgb[,]? pixels = BmpLoader.Read(bytes, out string error);
            PixelImage? image = pixels == null ? null : new PixelImage(pixels);
            entries.Add(new ImageEntry(name, image, error));
        }
        return entries;
    }
}