// The boat game's launcher (T87): Velopack's main program beside Boat.exe; at start it takes the player's channel, stays on a held version or goes back to the one kept before, else takes the channel's update in small steps, then starts the game.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Locators;
using Velopack.Sources;

namespace BoatLauncher
{
    public static class Program
    {
        public const string GameExe = "Boat.exe";
        public const string KeptFolder = "kept";
        public const string LogName = "updates.log";
        public const string FeedFile = "feed.txt";

        static readonly Stopwatch clock = Stopwatch.StartNew();
        static string logPath;

        [STAThread]
        public static int Main(string[] args)
        {
            VelopackApp.Build().SetAutoApplyOnStartup(false).Run();
            var command = Command.Parse(args);
            string here = AppContext.BaseDirectory;
            string baked = Path.Combine(here, FeedFile);
            if (command.Feed == null && File.Exists(baked)) command.Feed = File.ReadAllText(baked).Trim();
            var manager = Manager(command.Feed ?? here, null, false);
            if (manager == null || !manager.IsInstalled)
                return StartGame(here, command, "Boat (not installed: no updates)");
            string root = Directory.GetParent(Path.TrimEndingDirectorySeparator(VelopackLocator.Current.AppContentDir)).FullName;
            logPath = Path.Combine(root, LogName);
            string current = manager.CurrentVersion.ToString();
            string choicesPath = Path.Combine(root, Choices.FileName);
            var choices = Choices.Read(choicesPath);
            command.ApplyTo(choices, current);
            if (ShiftHeld()) Ask(choices, current, Kept(root, current));
            if (choices.Held && choices.StayOn != current && !choices.GoBack) choices.StayOn = current;
            choices.Write(choicesPath);
            Log($"start {current} channel {choices.Channel} installed-channel {VelopackLocator.Current.Channel} stay-on {(choices.Held ? choices.StayOn : "no")} go-back {(choices.GoBack ? "yes" : "no")}");

            if (choices.GoBack) return GoBack(root, here, command, choices, choicesPath, current);
            if (choices.Held)
                return StartGame(here, command, $"Boat {current} ({choices.Channel}), staying on this version: no updates until you let go");
            if (command.Feed == null)
                return StartGame(here, command, $"Boat {current}, no updates: this copy names no feed");

            bool otherChannel = choices.Channel != VelopackLocator.Current.Channel;
            var updater = Manager(command.Feed, choices.Channel, otherChannel);
            var pending = updater.UpdatePendingRestart;
            if (pending != null && pending.Version.ToString() != current)
            {
                Log($"taking {pending.Version}, downloaded at an earlier start: restarting into it");
                updater.WaitExitThenApplyUpdates(pending, true, true, command.Kept.ToArray());
                return 0;
            }
            Log($"asking the feed for {choices.Channel}, waiting at most {command.CheckSeconds} s");
            var check = Task.Run(() => updater.CheckForUpdatesAsync());
            UpdateInfo update;
            try
            {
                if (!check.Wait(TimeSpan.FromSeconds(command.CheckSeconds)))
                {
                    Log($"no answer from the feed in {command.CheckSeconds} s: started as it is, still asking");
                    StartGame(here, command, $"Boat {current} ({choices.Channel}), not checked: no answer from the updates");
                    return InTheBackground(root, updater, check, choices.Channel);
                }
                update = check.Result;
            }
            catch (Exception e)
            {
                Log($"check failed ({Inner(e).Message}): started as it is");
                return StartGame(here, command, $"Boat {current} ({choices.Channel}), not checked: no network");
            }
            if (update == null)
            {
                Log($"checked: {current} is the newest on {choices.Channel}");
                return StartGame(here, command, $"Boat {current} ({choices.Channel}), up to date");
            }
            string target = update.TargetFullRelease.Version.ToString();
            long bytes = Bytes(update);
            Log($"found {target} on {choices.Channel}: {Steps(update)}, {bytes / 1048576.0:0.00} MB");
            if (bytes > command.NowAtMost)
            {
                Log($"{target} is over {command.NowAtMost / 1048576.0:0.##} MB: started as it is, downloading it for the next start");
                StartGame(here, command, $"Boat {current} ({choices.Channel}), {target} is downloading: it starts next time");
                return InTheBackground(root, updater, Task.FromResult(update), choices.Channel);
            }
            try
            {
                Keep(root);
                updater.DownloadUpdatesAsync(update, null, CancellationToken.None).Wait();
                Log($"downloaded {target}: restarting into it");
                updater.WaitExitThenApplyUpdates(update.TargetFullRelease, true, true, command.Kept.ToArray());
                return 0;
            }
            catch (Exception e)
            {
                Log($"update to {target} failed ({Inner(e).Message}): started as it is");
                return StartGame(here, command, $"Boat {current} ({choices.Channel}), the update to {target} failed: started as it was");
            }
        }

        static long Bytes(UpdateInfo update)
        {
            if (update.IsDowngrade || update.DeltasToTarget == null || update.DeltasToTarget.Length == 0) return update.TargetFullRelease.Size;
            return update.DeltasToTarget.Sum(d => d.Size);
        }

        static string Steps(UpdateInfo update)
            => update.IsDowngrade || update.DeltasToTarget == null || update.DeltasToTarget.Length == 0
                ? "a full package"
                : $"{update.DeltasToTarget.Length} small steps";

        static int InTheBackground(string root, UpdateManager updater, Task<UpdateInfo> check, string channel)
        {
            try
            {
                if (!check.Wait(TimeSpan.FromMinutes(2))) { Log("still no answer from the feed after 2 minutes: given up until the next start"); return 0; }
                var update = check.Result;
                if (update == null) { Log($"checked late: nothing newer on {channel}"); return 0; }
                Keep(root);
                updater.DownloadUpdatesAsync(update, null, CancellationToken.None).Wait();
                Log($"downloaded {update.TargetFullRelease.Version} while the game ran: it starts next time");
            }
            catch (Exception e)
            {
                Log($"asking in the background failed ({Inner(e).Message}): until the next start");
            }
            return 0;
        }

        static int GoBack(string root, string here, Command command, Choices choices, string choicesPath, string current)
        {
            string kept = Kept(root, current);
            choices.GoBack = false;
            try
            {
                IUpdateSource source = kept != null
                    ? new OnlyVersion(new SimpleFileSource(new DirectoryInfo(Path.Combine(root, KeptFolder))), kept)
                    : command.Feed != null ? new OnlyBefore(Source(command.Feed), current) : null;
                var back = source == null ? null : new UpdateManager(source, new UpdateOptions { ExplicitChannel = KeptChannel(root) ?? choices.Channel, AllowVersionDowngrade = true });
                var check = back == null ? null : Task.Run(() => back.CheckForUpdatesAsync());
                if (check == null || !check.Wait(TimeSpan.FromSeconds(kept != null ? 30 : command.CheckSeconds)) || check.Result == null)
                {
                    choices.StayOn = current;
                    choices.Write(choicesPath);
                    Log("go back: no version before this one is kept or in the feed: staying on this one");
                    return StartGame(here, command, $"Boat {current} ({choices.Channel}), cannot go back: no version before this one is kept");
                }
                var update = check.Result;
                string target = update.TargetFullRelease.Version.ToString();
                back.DownloadUpdatesAsync(update, null, CancellationToken.None).Wait();
                choices.StayOn = target;
                choices.Write(choicesPath);
                Log($"go back from {current} to {target} ({(kept != null ? "kept on disk" : "from the feed")}), staying on it");
                back.WaitExitThenApplyUpdates(update.TargetFullRelease, true, true, command.Kept.ToArray());
                return 0;
            }
            catch (Exception e)
            {
                choices.StayOn = current;
                choices.Write(choicesPath);
                Log($"go back failed ({Inner(e).Message}): staying on {current}");
                return StartGame(here, command, $"Boat {current} ({choices.Channel}), going back failed: staying on this version");
            }
        }

        static UpdateManager Manager(string feed, string channel, bool allowDowngrade)
        {
            try
            {
                var options = new UpdateOptions { ExplicitChannel = channel, AllowVersionDowngrade = allowDowngrade };
                return new UpdateManager(Source(feed), options);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static IUpdateSource Source(string feed)
        {
            if (feed.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase))
                return new GithubSource(feed, null, true);
            if (feed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || feed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return new SimpleWebSource(feed, null, 0.5);
            return new SimpleFileSource(new DirectoryInfo(feed));
        }

        static void Keep(string root)
        {
            var local = VelopackLocator.Current.GetLatestLocalFullPackage();
            if (local == null) { Log("nothing to keep: no full package of this version on disk"); return; }
            string from = Path.Combine(VelopackLocator.Current.PackagesDir, local.FileName);
            if (!File.Exists(from)) { Log($"nothing to keep: {local.FileName} is not on disk"); return; }
            string folder = Path.Combine(root, KeptFolder);
            string fresh = folder + ".new";
            if (Directory.Exists(fresh)) Directory.Delete(fresh, true);
            Directory.CreateDirectory(fresh);
            File.Copy(from, Path.Combine(fresh, local.FileName));
            var asset = VelopackAsset.FromNupkgGenerateChecksumAsync(Path.Combine(fresh, local.FileName)).Result;
            string channel = VelopackLocator.Current.Channel;
            File.WriteAllText(Path.Combine(fresh, $"releases.{channel}.json"), FeedOf(asset, local.FileName));
            File.WriteAllText(Path.Combine(fresh, "channel.txt"), channel);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            Directory.Move(fresh, folder);
            Log($"kept {asset.Version} ({local.FileName}) to go back to");
        }

        public static string FeedOf(VelopackAsset asset, string fileName)
        {
            string Quote(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
            return "{\"Assets\":[{\"PackageId\":" + Quote(asset.PackageId) + ",\"Version\":" + Quote(asset.Version.ToString())
                + ",\"Type\":\"Full\",\"FileName\":" + Quote(fileName) + ",\"SHA1\":" + Quote(asset.SHA1) + ",\"SHA256\":" + Quote(asset.SHA256)
                + ",\"Size\":" + asset.Size + "}]}";
        }

        static string Kept(string root, string current)
        {
            string folder = Path.Combine(root, KeptFolder);
            if (!Directory.Exists(folder)) return null;
            string package = Directory.GetFiles(folder, "*-full.nupkg").FirstOrDefault();
            if (package == null) return null;
            string version = VelopackAsset.FromNupkgNoChecksum(package).Version.ToString();
            return version == current ? null : version;
        }

        static string KeptChannel(string root)
        {
            string file = Path.Combine(root, KeptFolder, "channel.txt");
            return File.Exists(file) ? File.ReadAllText(file).Trim() : null;
        }

        static int StartGame(string here, Command command, string line)
        {
            string game = Path.Combine(here, GameExe);
            Log($"starting the game: {line}");
            if (!File.Exists(game)) { Log($"no {GameExe} beside the launcher"); return 2; }
            var start = new ProcessStartInfo(game) { UseShellExecute = false, WorkingDirectory = here };
            foreach (var a in command.Game) start.ArgumentList.Add(a);
            start.ArgumentList.Add(UpdateLine.Flag);
            start.ArgumentList.Add(line);
            using (Process.Start(start)) { }
            return 0;
        }

        static void Ask(Choices choices, string current, string kept)
        {
            string channel = $"Boat {current}, {choices.Channel} channel.";
            if (choices.Held)
            {
                int answer = MessageBoxW(IntPtr.Zero, $"{channel}\nStaying on this version: no updates are taken.\n\nYes: take updates again from this start.\nNo: play this version.", "Boat", 0x4 | 0x20);
                if (answer == 6) { choices.StayOn = null; choices.GoBack = false; }
                return;
            }
            string backTo = kept != null ? $"go back to {kept} (kept on this computer)" : "go back to the version before (fetched)";
            int choice = MessageBoxW(IntPtr.Zero, $"{channel}\nUpdates are taken at each start.\n\nYes: {backTo} and stay on it.\nNo: stay on {current}, take no updates.\nCancel: just play.", "Boat", 0x3 | 0x20);
            if (choice == 6) choices.GoBack = true;
            else if (choice == 7) choices.StayOn = current;
        }

        static bool ShiftHeld() => (GetAsyncKeyState(0x10) & 0x8000) != 0;

        static Exception Inner(Exception e)
        {
            while (e is AggregateException && e.InnerException != null) e = e.InnerException;
            return e;
        }

        static void Log(string line)
        {
            string text = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} +{clock.ElapsedMilliseconds} ms {line}";
            try { Console.Out.WriteLine(text); Console.Out.Flush(); } catch (Exception) { }
            if (logPath == null) return;
            try
            {
                if (File.Exists(logPath) && new FileInfo(logPath).Length > 256 * 1024) File.Delete(logPath);
                File.AppendAllText(logPath, text + "\n");
            }
            catch (Exception) { }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int MessageBoxW(IntPtr owner, string text, string caption, uint type);

        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int key);
    }
}
