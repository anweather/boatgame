// One of the game's command-line switches (CommandLine.Switches): its name, the module that owns it, what holds when it is not given and the issue it is from.
public readonly struct CommandSwitch
{
    public readonly string name, owner, byDefault, issue;

    public CommandSwitch(string name, string owner, string byDefault, string issue = "")
    {
        this.name = name;
        this.owner = owner;
        this.byDefault = byDefault;
        this.issue = issue;
    }
}
