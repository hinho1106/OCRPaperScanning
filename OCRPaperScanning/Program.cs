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
        const string pngPath = ".\\P5(2)\\test\\P5(2)-01.png";

        static void Main(string[] args)
        {

            byte[] pngBytes = System.IO.File.ReadAllBytes(pngPath);

            List<OpenCvSharp.Rect> rectCVs = ImageProcessHandler.FindAnswerBoxes(pngBytes);

            //Conver OpenCV Rect to Tesseract Rect
            List<Tesseract.Rect> rectTesss = new List<Tesseract.Rect>();
            foreach(var rect in rectCVs)
            {
                rectTesss.Add(new Tesseract.Rect(rect.X, rect.Y, rect.Width, rect.Height));
            }

            OCRHandler.DetectAndReadAnswers(pngBytes, rectTesss);


            
        }


    }
}

