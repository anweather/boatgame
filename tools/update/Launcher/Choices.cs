// What a player has chosen about updates (T87): the channel, a version to stay on, and going back, kept as plain lines in updates.txt beside the game. A file another program holds is asked for a few times; one that stays held is left as it is (Unread) and the game starts all the same.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace BoatLauncher
{
    public sealed class Choices
    {
        public const string FileName = "updates.txt";
        public const string Stable = "stable";
        public const string Nightly = "nightly";

        public string Channel = Stable;
        public string StayOn;
        public bool GoBack;

        public bool Unread { get; private set; }

        public bool Held => !string.IsNullOrEmpty(StayOn);

        public static bool KnownChannel(string name) => name == Stable || name == Nightly;

        public static Choices Read(string path)
        {
            var choices = new Choices();
            if (!File.Exists(path)) return choices;
            string[] lines = null;
            if (!Patiently(() => lines = File.ReadAllLines(path)))
            {
                choices.Unread = true;
                return choices;
            }
            foreach (var raw in lines)
            {
                int colon = raw.IndexOf(':');
                if (colon < 0) continue;
                string key = raw.Substring(0, colon).Trim().ToLowerInvariant();
                string value = FirstWord(raw.Substring(colon + 1));
                if (key == "channel" && KnownChannel(value)) choices.Channel = value;
                else if (key == "stay on") choices.StayOn = IsNo(value) ? null : value;
                else if (key == "go back") choices.GoBack = IsYes(value);
            }
            return choices;
        }

        public bool Write(string path) => !Unread && Patiently(() => Put(path));

        static bool Patiently(Action work)
        {
            for (int tried = 1; ; tried++)
            {
                try
                {
                    work();
                    return true;
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                {
                    if (!HeldFile.AskedAgain(tried, false)) return false;
                }
                System.Threading.Thread.Sleep(HeldFile.RestMilliseconds);
            }
        }

        void Put(string path)
        {
            var text = new StringBuilder();
            text.Append("How Boat updates itself. Change a word after a colon, save this file, and start Boat again.\n");
            text.Append("Or hold Shift as Boat starts to choose.\n");
            text.Append("Your saves and settings are elsewhere, and no update, staying or going back touches them.\n\n");
            text.Append("channel: ").Append(Channel).Append("        (stable: the releases; nightly: each night's build that passed its checks)\n");
            text.Append("stay on: ").Append(Held ? StayOn : "no").Append("        (no: take each update at start; a version such as 0.0.12: stay on it, take none)\n");
            text.Append("go back: ").Append(GoBack ? "yes" : "no").Append("        (yes: at the next start, go back to the version before this one and stay on it)\n");
            string temporary = path + ".new";
            File.WriteAllText(temporary, text.ToString(), new UTF8Encoding(false));
            File.Move(temporary, path, true);
        }

        static string FirstWord(string value)
        {
            var words = value.Trim().Split(new[] { ' ', '\t' }, 2, StringSplitOptions.RemoveEmptyEntries);
            return words.Length == 0 ? "" : words[0].Trim().ToLowerInvariant();
        }

        static bool IsNo(string value) => value == "" || value == "no" || value == "none" || value == "false";

        static bool IsYes(string value) => value == "yes" || value == "true";
    }

    public sealed class Command
    {
        public string Channel;
        public bool Stay;
        public bool LetGo;
        public bool Back;
        public string Feed;
        public double CheckSeconds = 2.0;
        public long NowAtMost = 32L * 1024 * 1024;
        public readonly List<string> Kept = new List<string>();
        public readonly List<string> Game = new List<string>();

        public bool ChangesChoices => Channel != null || Stay || LetGo || Back;

        public static Command Parse(string[] args)
        {
            var command = new Command();
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                bool hasNext = i + 1 < args.Length;
                if (a == "--channel" && hasNext) command.Channel = args[++i].ToLowerInvariant();
                else if (a == "--stay") command.Stay = true;
                else if (a == "--let-go") command.LetGo = true;
                else if (a == "--back") command.Back = true;
                else if (a == "--feed" && hasNext) { command.Feed = args[++i]; command.Kept.Add(a); command.Kept.Add(command.Feed); }
                else if (a == "--check-seconds" && hasNext)
                {
                    command.CheckSeconds = double.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
                    command.Kept.Add(a);
                    command.Kept.Add(args[i]);
                }
                else if (a == "--now-at-most" && hasNext)
                {
                    command.NowAtMost = long.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
                    command.Kept.Add(a);
                    command.Kept.Add(args[i]);
                }
                else if (a.StartsWith("--veloapp-", StringComparison.Ordinal)) continue;
                else { command.Game.Add(a); command.Kept.Add(a); }
            }
            return command;
        }

        public void ApplyTo(Choices choices, string current)
        {
            if (Channel != null && Choices.KnownChannel(Channel)) choices.Channel = Channel;
            if (Stay) choices.StayOn = current;
            if (LetGo) { choices.StayOn = null; choices.GoBack = false; }
            if (Back) choices.GoBack = true;
        }
    }
}
