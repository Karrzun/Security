using System.IO;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;


namespace SeanWelton.Security.Steganography
{
    /// <summary>
    /// This approach uses the least significant bit of each pixel's color channel(s) to store one bit of information.
    /// The color channels can be chosen (R, G, B). The alpha channel is skipped in the process.
    /// </summary>
    public class LeastSignificantBitPng : ISteganographyStrategy
    {
        private const int END_OF_MESSAGE_BITS = 32;

        private const string FILE_FORMAT = ".png";
        private readonly System.Text.Encoding encoding = System.Text.Encoding.UTF8;

        private readonly string filePath;
        private readonly Texture2D texture = new Texture2D(2, 2);
        private readonly ColorChannel colorChannels;


        public LeastSignificantBitPng(string path, ColorChannel channels)
        {
            if (string.IsNullOrEmpty(path))
                throw new System.ArgumentNullException(nameof(path));

            if (!File.Exists(path))
                throw new System.IO.FileNotFoundException(nameof(path));

            if (!FILE_FORMAT.Equals(Path.GetExtension(path).ToLower()))
                throw new System.FormatException(Path.GetExtension(path));

            if (channels == ColorChannel.None)
                throw new System.ArgumentException("At least one color channel must be selected.", nameof(channels));

            filePath = path;
            colorChannels = channels;
            byte[] fileBytes = File.ReadAllBytesAsync(path).Result;
            ImageConversion.LoadImage(texture, fileBytes);
        }

        public void Encode(string message)
        {
            byte[] messageBytes = encoding.GetBytes(message);
            BitArray messageBits = new BitArray(messageBytes);
            Color32[] pixels = texture.GetPixels32();

            int availableBits = pixels.Length * GetColorChannelCount();

            if (messageBits.Length + END_OF_MESSAGE_BITS > availableBits)
                throw new System.ArgumentException("Message is too long and can not be encoded within the given file.", nameof(message));

            int bitIndex = 0;
            int writtenBits = 0;

            for (int pixelIndex = 0; pixelIndex < pixels.Length; pixelIndex++)
            {
                Color32 pixel = pixels[pixelIndex];

                foreach (ColorChannel channel in EnumerateChannels())
                {
                    if (bitIndex < messageBits.Length)
                    {
                        SetLeastSignificantBit(ref pixel, channel, messageBits[bitIndex]);
                        bitIndex++;
                    }
                    else if (writtenBits < END_OF_MESSAGE_BITS)
                    {
                        SetLeastSignificantBit(ref pixel, channel, false);
                        writtenBits++;
                    }
                    else
                    {
                        pixels[pixelIndex] = pixel;
                        texture.SetPixels32(pixels);
                        byte[] alteredBytes = texture.EncodeToPNG();
                        File.WriteAllBytes(filePath, alteredBytes);
                        return;
                    }
                }

                pixels[pixelIndex] = pixel;
            }
        }

        public string Decode()
        {
            Color32[] pixels = texture.GetPixels32();
            List<bool> readBits = new List<bool>();

            int endCounter = 0;
            for (int pixelIndex = 0; pixelIndex < pixels.Length; pixelIndex++)
            {
                Color32 pixel = pixels[pixelIndex];

                foreach (ColorChannel channel in EnumerateChannels())
                {
                    bool bit = GetLeastSignificantBit(pixel, channel);
                    readBits.Add(bit);

                    endCounter = bit ? 0 : endCounter + 1;

                    if (endCounter == END_OF_MESSAGE_BITS)
                    {
                        readBits.RemoveRange(readBits.Count - END_OF_MESSAGE_BITS, END_OF_MESSAGE_BITS);
                        byte[] readBytes = new BitArray(readBits.ToArray()).ToByteArray();
                        return encoding.GetString(readBytes);
                    }
                }
            }

            throw new System.InvalidOperationException("No valid end-of-message marker found.");
        }


        private static void SetLeastSignificantBit(ref Color32 pixel, ColorChannel channel, bool value)
        {
            byte channelValue = channel switch
            {
                ColorChannel.Red => pixel.r,
                ColorChannel.Green => pixel.g,
                ColorChannel.Blue => pixel.b,
                _ => throw new System.ArgumentOutOfRangeException(nameof(channel))
            };

            channelValue = value
                ? (byte)(channelValue | 1)
                : (byte)(channelValue & 0b11111110);

            switch (channel)
            {
                case ColorChannel.Red:
                    pixel.r = channelValue;
                    break;
                case ColorChannel.Green:
                    pixel.g = channelValue;
                    break;
                case ColorChannel.Blue:
                    pixel.b = channelValue;
                    break;
            }
        }

        private static bool GetLeastSignificantBit(Color32 pixel, ColorChannel channel)
        {
            return channel switch
            {
                ColorChannel.Red => (pixel.r & 1) == 1,
                ColorChannel.Green => (pixel.g & 1) == 1,
                ColorChannel.Blue => (pixel.b & 1) == 1,
                _ => throw new System.ArgumentOutOfRangeException(nameof(channel))
            };
        }

        private int GetColorChannelCount()
        {
            int count = 0;

            if (colorChannels.HasFlag(ColorChannel.Red)) count++;
            if (colorChannels.HasFlag(ColorChannel.Green)) count++;
            if (colorChannels.HasFlag(ColorChannel.Blue)) count++;

            return count;
        }

        private IEnumerable EnumerateChannels()
        {
            if (colorChannels.HasFlag(ColorChannel.Red)) yield return ColorChannel.Red;
            if (colorChannels.HasFlag(ColorChannel.Green)) yield return ColorChannel.Green;
            if (colorChannels.HasFlag(ColorChannel.Blue)) yield return ColorChannel.Blue;
        }
    }
}