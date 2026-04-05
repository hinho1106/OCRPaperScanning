using ImageMagick;    // NuGet: Magick.NET-Q8-AnyCPU
using OCRPaperScanning;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using Tesseract;        // NuGet: Tesseract
using static System.Net.Mime.MediaTypeNames;

namespace AnswerSheetOCR
{
    class Program
    {
        static void Main(string[] args)
        {
            string pdfPath = "P1(1)-1.pdf";
            string tessDataPath = ".\\tessdata"; // Path to your language data files

            
            // Define the boxes for Question 1 to 10 (Example coordinates)
            // You will need to adjust these based on the actual layout of the PDF
            var questionBoxes = new Dictionary<int, Tesseract.Rect>
            {
                { 1, new Tesseract.Rect(600, 310, 200, 80) }, // [cite: 1, 4]
                { 2, new Tesseract.Rect(600, 390, 200, 80) },
                { 3, new Tesseract.Rect(600, 470, 200, 80) }
                // ... continue mapping for questions 1-25
            };

            try
            {
                using (var engine = new TesseractEngine(tessDataPath, "eng", EngineMode.Default))
                {
                    // Restrict OCR to numbers if you only expect digits in the boxes
                    engine.SetVariable("tessedit_char_whitelist", "0123456789");

                    // Read the PDF using Magick.NET
                    var settings = new MagickReadSettings { Density = new Density(300) }; // High DPI for better OCR
                    using (var images = new MagickImageCollection())
                    {
                        images.Read(pdfPath, settings);

                        int pageNum = 1;
                        foreach (var image in images)
                        {
                            Console.WriteLine($"--- Processing Page {pageNum} ---");

                            // Convert MagickImage to a format Tesseract can use
                            byte[] memImage = image.ToByteArray(MagickFormat.Png);

                            //OpenCv Image Processing
                            List<OpenCvSharp.Rect> tempList = ImageProcessHandler.FindAnswerBoxes(memImage);

                            using (var ms = new System.IO.MemoryStream(memImage))
                            {
                                using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                                {
                                    foreach (var box in questionBoxes)
                                    {
                                        using (var page = engine.Process(pix, box.Value, PageSegMode.SingleLine))
                                        {
                                            string result = page.GetText().Trim();
                                            Console.WriteLine($"Question {box.Key}: {result}");
                                        }
                                    }
                                }
                            }
                            pageNum++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        
    }
}

