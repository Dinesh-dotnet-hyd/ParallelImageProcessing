using System;

using System.Collections.Generic;

using System.Drawing;

using System.IO;

using System.Threading.Tasks;

class Program

{

    static async Task Main()

    {

        string inputFolder = @"C:\Images\Input";

        string outputFolder = @"C:\Images\Output";

        Directory.CreateDirectory(inputFolder);

        Directory.CreateDirectory(outputFolder);

        // If you already have local images, copy them to inputFolder manually

        // OR specify them here and copy programmatically

        List<string> localImages = new List<string>

        {

            @"C:\Users\VDinesh.Chandra\source\repos\.Net\ParallelImageProcessing\ParallelImageProcessing\Cat.png",

            "C:\\Users\\VDinesh.Chandra\\source\\repos\\.Net\\ParallelImageProcessing\\ParallelImageProcessing\\Dog.png"

        };

        // Copy local images to input folder

        foreach (var imgPath in localImages)

        {

            string destPath = Path.Combine(inputFolder, Path.GetFileName(imgPath));

            File.Copy(imgPath, destPath, true);

        }

        Console.WriteLine("✅ Local images copied successfully!");

        // Step 2: Resize images in parallel using Parallel.ForEach

        var files = Directory.GetFiles(inputFolder, "*.*") // include all image types

                             .Where(f => f.EndsWith(".jpg") || f.EndsWith(".png"));

        Parallel.ForEach(files, file =>

        {

            ResizeImage(file, outputFolder, 150, 150);

        });

        Console.WriteLine("✅ All images resized successfully!");

    }

    static void ResizeImage(string inputPath, string outputFolder, int width, int height)

    {

        try

        {

            using (var image = Image.FromFile(inputPath))

            {

                var thumbnail = image.GetThumbnailImage(width, height, () => false, IntPtr.Zero);

                string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                thumbnail.Save(outputPath);

                Console.WriteLine($"Resized: {outputPath}");

            }

        }

        catch (Exception ex)

        {

            Console.WriteLine($"Failed to resize {inputPath}: {ex.Message}");

        }

    }

}
