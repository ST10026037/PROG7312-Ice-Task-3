using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace ImageDictionaryExperiment
{
    public class Program
    {
        private const string ImageFolder = "ProfilePics"; 
        private const int AccessCount = 10000;           
        private const int NumberOfImages = 10;           

        // Array of image file names
        private static readonly string[] ImageFiles =
            Enumerable.Range(1, NumberOfImages)
                      .Select(i => Path.Combine(ImageFolder, $"p{i}.jpg"))
                      .ToArray();

        public static void Main(string[] args)
        {
            Console.Title = "Image Dictionary Experiment";
            Console.WriteLine("--- Image Access Performance Experiment ---");
            Console.WriteLine($"Accessing {NumberOfImages} images {AccessCount} times each (Total accesses: {NumberOfImages * AccessCount}).\n");

            // Check if the image files are accessible
            if (!Directory.Exists(ImageFolder) || !ImageFiles.All(File.Exists))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"ERROR: The '{ImageFolder}' directory or required files (p1.jpg to p10.jpg) were not found.");
                Console.WriteLine("Please ensure 10 small JPEG images are created and placed in a folder named 'ProfilePics' in the application's execution directory.");
                Console.ResetColor();
                return;
            }

            // Run the experiment methods
            double diskTime = TimeDirectDiskAccess();
            Console.WriteLine(new string('-', 50));
            double dictTime = TimeDictionaryAccess();
            Console.WriteLine(new string('=', 50));

            // Display Final Results and Analysis
            DisplayResults(diskTime, dictTime);
        }

        /// <summary>
        /// Reads all 10 images 10,000 times directly from the disk. (The Baseline)
        /// </summary>
        public static double TimeDirectDiskAccess()
        {
            Console.WriteLine("A. DIRECT DISK ACCESS (Slow Baseline)");
            Console.WriteLine($"Starting {AccessCount} disk reads per image...");

            var stopwatch = Stopwatch.StartNew();

            // Loop 10,000 times for each of the 10 images
            for (int j = 0; j < AccessCount; j++)
            {
                foreach (string filePath in ImageFiles)
                {
                    // This simulates the chat client loading a user's image every time it's needed
                    byte[] imageBytes = File.ReadAllBytes(filePath);
                    // In a real scenario, 'imageBytes' would be used to draw the image.
                }
            }

            stopwatch.Stop();
            double elapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
            Console.WriteLine($"Total Disk Access Time: {elapsedMilliseconds:F2} ms");
            return elapsedMilliseconds;
        }

        /// <summary>
        /// Loads 10 images once into a Dictionary, then accesses them 10,000 times.
        /// Includes the initial load time in the total measurement. (The Optimization)
        /// </summary>
        public static double TimeDictionaryAccess()
        {
            Console.WriteLine("B. DICTIONARY ACCESS (Fast Lookup)");

            var stopwatch = Stopwatch.StartNew();

            // 1. INITIAL LOAD (The Memory Overhead/Penalty)
            Console.WriteLine("Step 1: Initial load of 10 images into memory (Dictionary)...");
            var profilePicCache = new Dictionary<string, byte[]>();

            foreach (string filePath in ImageFiles)
            {
                // The file name is used as the key
                string fileName = Path.GetFileName(filePath);
                byte[] imageBytes = File.ReadAllBytes(filePath);
                profilePicCache.Add(fileName, imageBytes);
            }

            // 2. REPEATED ACCESS (The Speed Improvement)
            Console.WriteLine($"Step 2: Starting {AccessCount} Dictionary lookups per image...");

            // Get the keys once for the loop
            string[] keys = profilePicCache.Keys.ToArray();

            // Loop 10,000 times for each of the 10 keys
            for (int j = 0; j < AccessCount; j++)
            {
                foreach (string key in keys)
                {
                    // This is the O(1) instantaneous lookup from RAM
                    byte[] imageBytes = profilePicCache[key];
                }
            }

            stopwatch.Stop();
            double elapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
            Console.WriteLine($"Total Dictionary Access Time (including load): {elapsedMilliseconds:F2} ms");
            return elapsedMilliseconds;
        }

        /// <summary>
        /// Displays a comparison of the two test results.
        /// </summary>
        private static void DisplayResults(double diskTime, double dictTime)
        {
            Console.WriteLine("\n--- EXPERIMENT RESULTS SUMMARY ---");
            Console.WriteLine($"1. Direct Disk Access (Baseline): {diskTime:F2} ms");
            Console.WriteLine($"2. Dictionary Access (Optimized): {dictTime:F2} ms");

            Console.WriteLine("\n--- CONCLUSION ---");
            if (dictTime < diskTime)
            {
                double improvementFactor = diskTime / dictTime;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅ Dictionary access is FASTER!");
                Console.WriteLine($"The optimized method was approximately {improvementFactor:F1} times faster.");
                Console.WriteLine("\nAnalysis:");
                Console.WriteLine("The time saved by avoiding repeated slow disk I/O far outweighs the one-time cost of loading the images into memory.");
                Console.WriteLine("This justifies the *extra memory* use for critical data like user profile pictures, which must be retrieved quickly.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠️ The Dictionary method was slower or similar.");
                Console.WriteLine("This is highly unlikely but suggests the overhead of the repeated dictionary lookups in this specific test environment exceeded the disk I/O time.");
            }
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
