using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace WeDraw.Coloring
{
    internal static class ColoringProgressStore
    {
        const int Magic = 0x57444331;
        static readonly object gate = new object();
        static readonly object fileGate = new object();
        static readonly Dictionary<string, byte[]> latest = new Dictionary<string, byte[]>();
        static Task pending = Task.CompletedTask;

        internal static string PathFor(bool fill, string id) =>
            Path.Combine(Application.persistentDataPath, "WeDrawColoring",
                fill ? "ColorFill" : "Paint", id + ".wdcolor");

        internal static bool Load(bool fill, ColoringPicture picture, Color32[] pixels)
        {
            string path = PathFor(fill, picture.saveId);
            byte[] data;
            lock (gate) latest.TryGetValue(path, out data);
            if (data == null)
            {
                lock (fileGate)
                {
                    if (!File.Exists(path)) return false;
                    data = File.ReadAllBytes(path);
                }
            }
            if (data.Length != 16 + pixels.Length * 4 ||
                BitConverter.ToInt32(data, 0) != Magic ||
                BitConverter.ToInt32(data, 4) != picture.Width ||
                BitConverter.ToInt32(data, 8) != picture.Height ||
                BitConverter.ToInt32(data, 12) != pixels.Length) return false;
            for (int i = 0; i < pixels.Length; i++)
            {
                int at = 16 + i * 4;
                pixels[i] = picture.LabelAt(i) > 0
                    ? new Color32(data[at], data[at + 1], data[at + 2], data[at + 3])
                    : default;
            }
            return true;
        }

        internal static void Queue(bool fill, ColoringPicture picture, Color32[] pixels)
        {
            string path = PathFor(fill, picture.saveId);
            var data = new byte[16 + pixels.Length * 4];
            Buffer.BlockCopy(BitConverter.GetBytes(Magic), 0, data, 0, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(picture.Width), 0, data, 4, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(picture.Height), 0, data, 8, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(pixels.Length), 0, data, 12, 4);
            for (int i = 0; i < pixels.Length; i++)
            {
                int at = 16 + i * 4; Color32 c = pixels[i];
                data[at] = c.r; data[at + 1] = c.g; data[at + 2] = c.b; data[at + 3] = c.a;
            }
            lock (gate)
            {
                latest[path] = data;
                pending = pending.ContinueWith(_ => Write(path, data), TaskScheduler.Default);
            }
        }

        static void Write(string path, byte[] data)
        {
            try
            {
                lock (fileGate)
                {
                    lock (gate) if (latest[path] != data) return;
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    string temporary = path + ".tmp";
                    File.WriteAllBytes(temporary, data);
                    if (File.Exists(path)) File.Replace(temporary, path, null);
                    else File.Move(temporary, path);
                }
            }
            catch (Exception error) { Debug.LogError("[WeDraw Coloring] Save failed: " + error.Message); }
        }

        internal static void Flush()
        {
            Task task;
            lock (gate) task = pending;
            task.GetAwaiter().GetResult();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            Flush();
            lock (gate) { latest.Clear(); pending = Task.CompletedTask; }
        }
    }
}
