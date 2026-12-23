// SPDX-License-Identifier: Apache-2.0
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ARRift.Core;
using UnityEngine;

namespace ARRift.Diagnostics
{
    /// <summary>
    /// Privacy-first local ring-buffered diagnostic logger.
    /// Zero remote telemetry or crash-reporting SDKs are used in v1.0.
    /// Logs are exported ONLY when explicitly triggered by the user.
    /// </summary>
    public sealed class DiagnosticLogger : IDiagnosticLogger
    {
        private const int MaxEntries = 500;
        private readonly Queue<string> _entries = new Queue<string>(MaxEntries);
        private readonly object _sync = new object();
        private readonly bool _mirrorToUnityConsole;

        public DiagnosticLogger(bool mirrorToUnityConsole = true)
        {
            _mirrorToUnityConsole = mirrorToUnityConsole;
        }

        public void Info(string category, string message)
        {
            Append("INFO", category, message);
            if (_mirrorToUnityConsole)
            {
                Debug.Log($"[AR_RIFT:{category}] {message}");
            }
        }

        public void Warning(string category, string message)
        {
            Append("WARN", category, message);
            if (_mirrorToUnityConsole)
            {
                Debug.LogWarning($"[AR_RIFT:{category}] {message}");
            }
        }

        public void Error(string category, string message)
        {
            Append("ERROR", category, message);
            if (_mirrorToUnityConsole)
            {
                Debug.LogError($"[AR_RIFT:{category}] {message}");
            }
        }

        public string GetRecentLogsText(int maxEntries = 100)
        {
            lock (_sync)
            {
                var sb = new StringBuilder();
                int skip = Mathf.Max(0, _entries.Count - maxEntries);
                int idx = 0;
                foreach (string line in _entries)
                {
                    if (idx++ >= skip)
                    {
                        sb.AppendLine(line);
                    }
                }

                return sb.ToString();
            }
        }

        public string ExportLogsToFile()
        {
            string exportDir = Path.Combine(Application.persistentDataPath, "Diagnostics");
            if (!Directory.Exists(exportDir))
            {
                Directory.CreateDirectory(exportDir);
            }

            string fileName = $"ar_rift_diag_{DateTime.UtcNow:yyyyMMdd_HHmmss}.log";
            string fullPath = Path.Combine(exportDir, fileName);

            var sb = new StringBuilder();
            sb.AppendLine("=== AR RIFT LOCAL DIAGNOSTIC EXPORT ===");
            sb.AppendLine($"Timestamp (UTC): {DateTime.UtcNow:O}");
            sb.AppendLine($"Unity Version: {Application.unityVersion}");
            sb.AppendLine($"Platform: {Application.platform}");
            sb.AppendLine($"Device Model: {SystemInfo.deviceModel}");
            sb.AppendLine($"OS: {SystemInfo.operatingSystem}");
            sb.AppendLine($"Graphics API: {SystemInfo.graphicsDeviceType}");
            sb.AppendLine($"GPU: {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsMemorySize} MB)");
            sb.AppendLine($"System RAM: {SystemInfo.systemMemorySize} MB");
            sb.AppendLine("--------------------------------------");
            sb.Append(GetRecentLogsText(MaxEntries));

            File.WriteAllText(fullPath, sb.ToString(), new UTF8Encoding(false));
            Info("Diagnostics", $"Exported local log to {fullPath}");
            return fullPath;
        }

        private void Append(string level, string category, string message)
        {
            string line = $"{DateTime.UtcNow:HH:mm:ss.fff} [{level}] [{category}] {message}";
            lock (_sync)
            {
                if (_entries.Count >= MaxEntries)
                {
                    _entries.Dequeue();
                }

                _entries.Enqueue(line);
            }
        }
    }
}
