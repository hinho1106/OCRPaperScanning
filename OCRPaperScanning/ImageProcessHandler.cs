using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace OCRPaperScanning
{
    internal static class ImageProcessHandler
    {
        static public List<OpenCvSharp.Rect> FindAnswerBoxes(byte[] imageBytes)
        {
            // 1. Pre-process: Grayscale and Threshold to find lines
            Console.WriteLine("Reading in Color form");
            Mat inputImage = Cv2.ImDecode(imageBytes, ImreadModes.Color);
            Mat grayImage = new Mat();
            Mat OutputImage = inputImage;
            Console.WriteLine("Converting to image gray scale");
            Cv2.CvtColor(inputImage, grayImage, ColorConversionCodes.BGR2GRAY);

            //Debug: Showing image
            //Cv2.ImShow("Debug--gray", inputImage);
            //Console.WriteLine("Press a key to continue");
            //Cv2.WaitKey(0);

            Mat binary = new Mat();
            Cv2.AdaptiveThreshold(grayImage, binary, 255, AdaptiveThresholdTypes.MeanC, ThresholdTypes.BinaryInv, 15, 2);

            // 2. Identify horizontal and vertical lines to isolate the grid
            Mat horizontal = binary.Clone();
            Mat vertical = binary.Clone();

            int scale = 15; // Adjust based on box size
            Mat horizontalKernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(horizontal.Cols / scale, 1));
            Cv2.Erode(horizontal, horizontal, horizontalKernel);
            Cv2.Dilate(horizontal, horizontal, horizontalKernel);

            Mat verticalKernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(1, vertical.Rows / scale));
            Cv2.Erode(vertical, vertical, verticalKernel);
            Cv2.Dilate(vertical, vertical, verticalKernel);

            // 3. Combine lines to find intersections (the corners)
            Mat mask = new Mat();
            Cv2.Add(horizontal, vertical, mask);

            // 4. Find Contours of the boxes
            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(mask, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            List<OpenCvSharp.Rect> boxRects = new List<OpenCvSharp.Rect>();
            foreach (var contour in contours)
            {
                var rect = Cv2.BoundingRect(contour);
                // Filter by size: Only keep rectangles that look like an answer box
                if (rect.Width > 50 && rect.Height > 20)
                {
                    Cv2.Rectangle(OutputImage, rect, Scalar.Red, 2);
                    boxRects.Add(rect);
                    Console.WriteLine(rect);
                }
            }

            //Debug: Showing image
            //Cv2.ImShow("output", OutputImage);
            //Console.WriteLine("Press a key to continue");
            //Cv2.WaitKey(0);
            Cv2.ImWrite("test.png", OutputImage);
            return boxRects.OrderBy(r => r.Y).ThenBy(r => r.X).ToList();
        }
    }
}
