using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MiniPOS.DataHelpers
{
    public class ImageConversion
    {
        public static double sizeinKB;

        public ImageHolder ConvertToBase64Image(String pic,String ext,String size)
        {
            ImageHolder returnImage = new ImageHolder();
            try
            {
                string base64 = "";
                double compresssize = 0;
                sizeinKB = double.Parse(size)/1000;
                Image img = Base64ToBitmap(pic);
                byte[] imageBytes;
                if (sizeinKB < 500)
                {
                    imageBytes = Imagese2(img);
                    base64 = Convert.ToBase64String(imageBytes, 0, imageBytes.Length);
                    compresssize = double.Parse(size);
                }
                else
                {
                    var scaled = ScaleDownToKb(img, 300, 60);
                    img = scaled;
                    imageBytes = Imagese2(img);
                    compresssize = imageBytes.Length / 1024;
                    base64 = Convert.ToBase64String(imageBytes, 0, imageBytes.Length);
                    compresssize = imageBytes.Length;
                }
                returnImage = new ImageHolder()
                {
                    base64String = base64,
                    extension = ext,
                    size = compresssize.ToString()
                };
            }
            catch(Exception ex)
            {
                returnImage = new ImageHolder()
                {
                    base64String = null,
                    extension = null,
                    size = null
                };
            }
            return returnImage;
                
        }
        public Bitmap Base64ToBitmap(String encodedString)
        {
            try
            {
                String pureBase64Encoded = encodedString.Substring(encodedString.IndexOf(",") + 1);
                byte[] byteBuffer = Convert.FromBase64String(pureBase64Encoded);
                MemoryStream memoryStream = new MemoryStream(byteBuffer);
                memoryStream.Position = 0;

                Bitmap decodedBitmap = (Bitmap)Bitmap.FromStream(memoryStream);
                memoryStream.Close();
                memoryStream = null;
                byteBuffer = null;
                return decodedBitmap;
            }
            catch(Exception ex)
            {
                return null;
            }
            
        }
        public double getImageSize(string fileName)
        {
            double size = new FileInfo(fileName).Length;
            return (size / 1024);
        }
        public string getImageExtention(string fileName)
        {
            string[] words = fileName.Split('.');
            string remarks = words[1].ToString();
            return remarks;
        }
        public byte[] Imagese2(Image path)
        {
            byte[] imageBytes;
            
            using (MemoryStream mStreams = new MemoryStream())
            {
                Bitmap bmp = new Bitmap(path);
                bmp.Save(mStreams, ImageFormat.Jpeg);
                imageBytes = mStreams.ToArray();
                mStreams.Close();
                mStreams.Dispose();
                return imageBytes;
            }
            
            
        }
        public static Image ConvertImage(Image originalStream, ImageFormat format)
        {
            var image = originalStream;
            var stream = new MemoryStream();
            image.Save(stream, format);
            stream.Position = 0;
            Image imgs = Bitmap.FromStream(stream);
            stream.Close();
            stream.Dispose();
            return imgs;
        }
        public static Image ScaleDownToKb(Image img, long targetKilobytes, long quality)
        {
            //DateTime start = DateTime.Now;
            //DateTime end;

            float h, w;
            float halfFactor = 100; // halves itself each iteration
            float testPerc = 100;
            var direction = -1;
            long lastSize = 0;
            var iteration = 0;
            var origH = img.Height;
            var origW = img.Width;

            // if already below target, just return the image
            var size = GetImageFileSizeBytes(img, 250000, quality);
            if (size < targetKilobytes * 1024)
            {
                sizeinKB = size / 1024;
                //end = DateTime.Now;
                //Console.WriteLine("================ DONE.  ITERATIONS: " + iteration + " " + end.Subtract(start));
                return img;
            }

            while (true)
            {
                iteration++;

                halfFactor /= 2;
                testPerc += halfFactor * direction;

                h = origH * testPerc / 100;
                w = origW * testPerc / 100;

                var test = ScaleImage(img, (int)w, (int)h);
                size = GetImageFileSizeBytes(test, 50000, quality);

                var byteTarg = targetKilobytes * 1024;
                //Console.WriteLine(iteration + ": " + halfFactor + "% (" + testPerc + ") " + size + " " + byteTarg);

                if ((Math.Abs(byteTarg - size) / (double)byteTarg) < .1 || size == lastSize || iteration > 15 /* safety measure */)
                {
                    //end = DateTime.Now;
                    //Console.WriteLine("================ DONE.  ITERATIONS: " + iteration + " " + end.Subtract(start));
                    return test;
                }

                if (size > targetKilobytes * 1024)
                {
                    direction = -1;
                }
                else
                {
                    direction = 1;
                }

                lastSize = size;
            }
        }
        public static long GetImageFileSizeBytes(Image image, int estimatedSize, long quality)
        {
            long jpegByteSize;
            using (var ms = new MemoryStream(estimatedSize))
            {
                SaveJpeg(image, ms, quality);
                jpegByteSize = ms.Length;
            }
            return jpegByteSize;
        }
        public static void SaveJpeg(Image image, MemoryStream ms, long quality)
        {
            try
            {
                ((Bitmap)image).Save(ms, FindEncoder(ImageFormat.Jpeg), GetEncoderParams(quality));
            }
            catch(Exception ex)
            {
                image = new Bitmap(image);
                image.Save(ms, FindEncoder(ImageFormat.Jpeg), GetEncoderParams(quality));
            }
            
        }
        public static void SaveJpeg(Image image, string filename, long quality)
        {
            ((Bitmap)image).Save(filename, FindEncoder(ImageFormat.Jpeg), GetEncoderParams(quality));
        }
        public static ImageCodecInfo FindEncoder(ImageFormat format)
        {

            if (format == null)
                throw new ArgumentNullException("format");

            foreach (ImageCodecInfo codec in ImageCodecInfo.GetImageEncoders())
            {
                if (codec.FormatID.Equals(format.Guid))
                {
                    return codec;
                }
            }

            return null;
        }
        public static EncoderParameters GetEncoderParams(long quality)
        {
            System.Drawing.Imaging.Encoder encoder = System.Drawing.Imaging.Encoder.Quality;
            //Encoder encoder = new Encoder(ImageFormat.Jpeg.Guid);
            EncoderParameters eparams = new EncoderParameters(1);
            EncoderParameter eparam = new EncoderParameter(encoder, quality);
            eparams.Param[0] = eparam;
            return eparams;
        }
        public static Image ScaleImage(Image img, int outW, int outH)
        {
            Bitmap outImg = new Bitmap(outW, outH, img.PixelFormat);
            outImg.SetResolution(img.HorizontalResolution, img.VerticalResolution);
            Graphics graphics = Graphics.FromImage(outImg);
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.DrawImage(img, new Rectangle(0, 0, outW, outH), new Rectangle(0, 0, img.Width, img.Height), GraphicsUnit.Pixel);
            graphics.Dispose();

            return outImg;
        }
    }
}
