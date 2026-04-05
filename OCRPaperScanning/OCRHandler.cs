using System;
using System.Collections.Generic;
using System.Text;
using Tesseract;

namespace OCRPaperScanning
{
    internal class OCRHandler
    {
        const string tessDataPath = ".\\tessdata"; // Path to your language data files

        public static void DetectAndReadAnswers(byte[] imageBytes, List<Tesseract.Rect> rects)
        {
            try
            {
                using (var engine = new TesseractEngine(tessDataPath, "eng+equ", EngineMode.Default))
                {


                    using (var ms = new System.IO.MemoryStream(imageBytes))
                    {
                        using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                        {
                            foreach (var rect in rects)
                            {
                                using (var page = engine.Process(pix, rect, PageSegMode.SingleLine))
                                {
                                    string result = page.GetText().Trim();
                                    Console.WriteLine($"{result}");
                                }
                            }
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
