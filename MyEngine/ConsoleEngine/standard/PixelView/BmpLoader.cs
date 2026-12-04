// 파일에서 읽은 색 하나. 0~255
readonly record struct Rgb(byte R, byte G, byte B);
 
// 24비트 BMP(압축 없음)의 바이트에서 픽셀 색을 꺼낸다
static class BmpLoader
{
    public const int MaxSize = 32;            // 이 실습은 32×32까지
 
    public static Rgb[,]? Read(byte[] bytes, out string error)
    {
        error = "";
        if (bytes.Length < 54 || bytes[0] != 'B' || bytes[1] != 'M')
        {
            error = "not a BMP file";
            return null;
        }
        int offset = BitConverter.ToInt32(bytes, 10);     // 픽셀이 시작하는 곳
        int width = BitConverter.ToInt32(bytes, 18);
        int height = BitConverter.ToInt32(bytes, 22);     // 음수면 위에서 아래로
        int bits = BitConverter.ToInt16(bytes, 28);
        int compression = BitConverter.ToInt32(bytes, 30);
        if (bits != 24 || compression != 0)
        {
            error = $"24-bit BMP only (this one is {bits}-bit)";
            return null;
        }
        bool bottomUp = height > 0;
height = Math.Abs(height);
if (width < 1 || height < 1 || width > MaxSize || height > MaxSize)
{
    error = $"size {width}x{height} (up to {MaxSize}x{MaxSize})";
    return null;
}
int stride = (width * 3 + 3) / 4 * 4;              // 한 줄은 4바이트의 배수
if (offset + stride * height > bytes.Length)
{
    error = "file is cut short";
    return null;
}
var pixels = new Rgb[height, width];
        for (int row = 0; row < height; row++)
        {
            int y = bottomUp ? height - 1 - row : row;     // 파일의 첫 줄 = 그림의 맨 아래 줄
            int start = offset + row * stride;
            for (int x = 0; x < width; x++)
            {
                int i = start + x * 3;                     // B, G, R 순서
                pixels[y, x] = new Rgb(bytes[i + 2], bytes[i + 1], bytes[i]);
            }
        }
        return pixels;
    }
}