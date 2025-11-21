using CsvHelper;
using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using ZstdNet;

namespace WWM_Locale_Editor
{
    internal class WWMLocale
    {
        public static byte[] Extract(string inputFile)
        {
            var localeEntries = Decompress(inputFile);
            return WriteCsvData(localeEntries);
        }
        public static byte[] ReImport(string inputFile, string inputCsv)
        {
            var localeEntries = Decompress(inputFile);
            var dict = ReadCsvData(inputCsv);
            foreach (var entry in localeEntries)
            {
                entry.ReImport(dict);
            }
            return Compress(localeEntries);
        }
        private class LocaleEntry
        {
            public byte[] Data;
            public List<TextEntry> TextEntries;
            public byte[] HeaderData;
            public bool IsLocale;
            public class TextEntry
            {
                public string Id { get; set; }
                public string Text { get; set; }
                [Ignore] public long TextOffset { get; set; }
                [Ignore] public long TableOffset { get; set; }
                [Ignore] public int TextBytesLen { get; set; }
            }
            public LocaleEntry(byte[] data, bool isLocaleFile)
            {
                Data = data;
                IsLocale = isLocaleFile;
                if (isLocaleFile) GetText();
            }
            public void GetText()
            {
                if (!IsLocale) return;
                if (TextEntries == null)
                    TextEntries = new List<TextEntry>();
                else
                    TextEntries.Clear();

                using (MemoryStream ms = new MemoryStream(Data))
                {
                    using (BinaryReader br = new BinaryReader(ms))
                    {
                        br.BaseStream.Seek(0, SeekOrigin.Begin);
                        var count = br.ReadInt32();
                        HeaderData = br.ReadBytes((int)GetTableOffset(count) - 4);
                        for (int i = 0; i < count; i++)
                        {
                            var current = br.BaseStream.Position;
                            var id = BytesToHex(br.ReadBytes(8));
                            var offset = br.ReadInt32();
                            var len = br.ReadInt32();
                            var entry = new TextEntry() { Id = id, TableOffset = current, TextOffset = offset + current + 8, TextBytesLen = len };
                            var tempPos = br.BaseStream.Position;
                            br.BaseStream.Seek(entry.TextOffset, SeekOrigin.Begin);
                            entry.Text = Encoding.UTF8.GetString(br.ReadBytes(len));
                            TextEntries.Add(entry);
                            br.BaseStream.Position = tempPos;
                        }
                    }
                }
            }
            public void ReImport(Dictionary<string, string> dict)
            {
                if (TextEntries == null) return;
                using (var ms = new MemoryStream())
                {
                    using (BinaryWriter bw = new BinaryWriter(ms))
                    {
                        var count = TextEntries.Count;
                        bw.Write(count);
                        bw.Write(HeaderData);
                        var zeros = new byte[0x10];
                        for (int i = 0; i < count; i++)
                        {
                            TextEntries[i].TableOffset = bw.BaseStream.Position;
                            bw.Write(zeros);
                        }
                        for (int i = 0; i < TextEntries.Count; i++)
                        {
                            var entry = TextEntries[i];
                            entry.TextOffset = bw.BaseStream.Position;
                            if (Convert.ToInt64(entry.Id, 16) != 0)
                            {
                                var text = entry.Text;
                                dict.TryGetValue(entry.Id, out text);
                                var textBytes = Encoding.UTF8.GetBytes(text);
                                entry.TextBytesLen = textBytes.Length;
                                bw.Write(textBytes);
                            }
                            else
                            {
                                entry.TextBytesLen = 0;
                            }
                            var tempPos = bw.BaseStream.Position;
                            bw.BaseStream.Seek(entry.TableOffset, SeekOrigin.Begin);
                            bw.Write(HexToBytes(entry.Id));
                            bw.Write((uint)(entry.TextOffset - entry.TableOffset - 8));
                            bw.Write(entry.TextBytesLen);
                            bw.BaseStream.Seek(tempPos, SeekOrigin.Begin);
                        }
                        Data = ms.ToArray();
                    }
                }

            }
            private long GetTableOffset(int entryCount)
            {
                if (entryCount <= 8)
                {
                    return 24 + 24;
                }
                else if (entryCount <= 128)
                {
                    return 32 + 24;
                }
                else if (entryCount <= 256)
                {
                    return 272 + 24;
                }
                else
                {
                    return 552;
                }
            }
            private string BytesToHex(byte[] bytes, bool uppercase = false)
            {
                if (bytes == null)
                    throw new ArgumentNullException(nameof(bytes));

                var hex = BitConverter.ToString(bytes).Replace("-", "");
                return uppercase ? hex.ToUpper() : hex.ToLower();
            }

            private byte[] HexToBytes(string hex)
            {
                if (hex == null)
                    throw new ArgumentNullException(nameof(hex));

                hex = hex.Replace(" ", "").Replace("-", "").Trim();

                if (hex.Length == 0)
                    return Array.Empty<byte>();

                if (hex.Length % 2 != 0)
                    throw new FormatException("Invalid hex string!");

                int len = hex.Length / 2;
                byte[] result = new byte[len];

                for (int i = 0; i < len; i++)
                {
                    result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
                }

                return result;
            }
        }
        private static byte[] WriteCsvData(List<LocaleEntry> items)
        {
            var result = new MemoryStream();
            var records = new List<LocaleEntry.TextEntry>();
            foreach (var item in items)
            {
                if (item.IsLocale == false) continue;
                if (item.TextEntries == null)
                    item.GetText();
                records.AddRange(item.TextEntries.Where(entry => Convert.ToInt64(entry.Id, 16) != 0));
            }
            using (var writer = new StreamWriter(result))
            {
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(records);
                }
            }
            return result.ToArray();
        }
        private static Dictionary<string, string> ReadCsvData(string csvFile)
        {
            var result = new Dictionary<string, string>();
            using (var reader = new StreamReader(csvFile))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<LocaleEntry.TextEntry>();
                foreach (var record in records)
                {
                    if (string.IsNullOrEmpty(record.Id)) continue;
                    result.Add(record.Id, record.Text);
                }
            }
            return result;
        }
        private static List<LocaleEntry> Decompress(string inputFile)
        {
            var result = new List<LocaleEntry>();
            using (FileStream fs = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
            {
                using (BinaryReader br = new BinaryReader(fs))
                {
                    var magic = br.ReadBytes(4);
                    if (magic.Length != 4 || magic[0] != 0xEF || magic[1] != 0xBE || magic[2] != 0xAD || magic[3] != 0xDE)
                        throw new Exception("Unsupported file!");
                    br.ReadUInt32();
                    var fileCount = br.ReadUInt32();
                    var offsetCount = fileCount + 1;
                    var offsets = new uint[offsetCount];
                    for (int i = 0; i < offsetCount; i++)
                    {
                        offsets[i] = br.ReadUInt32();
                    }
                    var dataStart = br.BaseStream.Position;
                    for (int i = 0; i < fileCount; i++)
                    {
                        var currentOffset = offsets[i];
                        var nextOffset = offsets[i + 1];
                        var blockLen = nextOffset - currentOffset;
                        br.BaseStream.Seek(dataStart + currentOffset, SeekOrigin.Begin);
                        var compBlock = br.ReadBytes((int)blockLen);
                        byte compType = compBlock[0];
                        var compSize = BitConverter.ToUInt32(compBlock, 1);
                        var decompSize = BitConverter.ToUInt32(compBlock, 5);
                        byte[] compDataPart = new byte[compBlock.Length - 9];
                        Buffer.BlockCopy(compBlock, 9, compDataPart, 0, compDataPart.Length);
                        if (compType == 0x04)
                        {
                            using (var decompressor = new Decompressor())
                            {
                                byte[] decompData = decompressor.Unwrap(compDataPart);
                                var entry = new LocaleEntry(decompData, i != 0);
                                result.Add(entry);
                            }
                        }
                    }
                }
            }
            return result;
        }

        private static byte[] Compress(List<LocaleEntry> entries)
        {
            var ms = new MemoryStream();
            var blockCount = entries.Count;
            var offsetCount = blockCount + 1;
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                // ----- HEADER -----
                bw.Write(new byte[] { 0xEF, 0xBE, 0xAD, 0xDE });  // magic
                bw.Write((uint)1);                                // version
                bw.Write((uint)blockCount);                       // offset count
                long offsetTablePos = bw.BaseStream.Position;
                for (int i = 0; i < offsetCount; i++)
                    bw.Write(0);
                uint[] offsets = new uint[offsetCount];
                long blockStartPos = bw.BaseStream.Position;
                using (var compressor = new Compressor())
                {
                    for (int i = 0; i < blockCount; i++)
                    {
                        offsets[i] = (uint)(bw.BaseStream.Position - blockStartPos);
                        byte[] compData = compressor.Wrap(entries[i].Data);

                        // HEADER 9 BYTE
                        bw.Write((byte)0x04);                      // compType
                        bw.Write((uint)compData.Length);           // compSize
                        bw.Write((uint)entries[i].Data.Length);    // decompSize

                        // compressed payload
                        bw.Write(compData);
                    }
                    offsets[offsetCount - 1] = (uint)(bw.BaseStream.Length - blockStartPos);
                }

                bw.BaseStream.Seek(offsetTablePos, SeekOrigin.Begin);
                for (int i = 0; i < offsetCount; i++)
                    bw.Write(offsets[i]);
            }
            return ms.ToArray();
        }
    }
}
