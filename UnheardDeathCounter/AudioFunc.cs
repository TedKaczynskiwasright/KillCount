
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;
using UnityEngine.Networking;

namespace KillCount
{
    public static class Audio
    {
        private static readonly Dictionary<string, AudioClip> clips =
            new Dictionary<string, AudioClip>(StringComparer.OrdinalIgnoreCase);

        private static AudioSource source;

        public static IEnumerator LoadAll()
        {
            GameObject holder = new GameObject("KillCountAudio");
            holder.hideFlags = HideFlags.HideAndDontSave;
            UnityEngine.Object.DontDestroyOnLoad(holder);

            source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;

            string folder = Path.Combine(
                MelonEnvironment.UserDataDirectory,
                "Mp3Cache"
            );

            Directory.CreateDirectory(folder);

            Assembly assembly = typeof(Audio).Assembly;

            foreach (string resource in assembly.GetManifestResourceNames())
            {
                if (!resource.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                    continue;

                string name = FileName(resource);
                string path = Path.Combine(folder, name);

                try
                {
                    using (Stream input = assembly.GetManifestResourceStream(resource))
                    {
                        if (input == null)
                        {
                            MelonLogger.Error("Missing resource: " + resource);
                            continue;
                        }

                        using (FileStream output = File.Create(path))
                        {
                            input.CopyTo(output);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Error("Extract error: " + name + " - " + ex.Message);
                    continue;
                }

                UnityWebRequest request = null;

                try
                {
                    request = UnityWebRequestMultimedia.GetAudioClip(
                        new Uri(path).AbsoluteUri,
                        AudioType.MPEG
                    );
                }
                catch (Exception ex)
                {
                    MelonLogger.Error("Request error: " + name + " - " + ex.Message);
                    continue;
                }

                yield return request.SendWebRequest();

                try
                {
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        MelonLogger.Error("Load error: " + name + " - " + request.error);
                    }
                    else
                    {
                        AudioClip clip = DownloadHandlerAudioClip.GetContent(request);

                        if (clip != null)
                            clips[name] = clip;
                        else
                            MelonLogger.Error("Null audio clip: " + name);
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Error("Audio error: " + name + " - " + ex.Message);
                }
                finally
                {
                    if (request != null)
                        request.Dispose();
                }
            }

            MelonLogger.Msg("Loaded " + clips.Count + " MP3 files");
        }

        public static void Play(string fileName)
        {
            AudioClip clip;

            if (source == null || !clips.TryGetValue(fileName, out clip))
            {
                MelonLogger.Warning("Audio not found: " + fileName);
                return;
            }

            source.PlayOneShot(clip);
        }

        public static void Stop()
        {
            if (source != null)
                source.Stop();
        }

        private static string FileName(string resource)
        {
            int dot = resource.LastIndexOf('.', resource.Length - 5);

            return dot >= 0
                ? resource.Substring(dot + 1)
                : resource;
        }
    }
}
