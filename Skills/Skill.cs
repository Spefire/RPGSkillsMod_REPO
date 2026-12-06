using System.Collections.Generic;

public class Skill
{
    private readonly List<KeyValuePair<string, object[]>> properties = new List<KeyValuePair<string, object[]>>();
    private string name;
    private string description;

    public string Name
    {
        get { return Loc.Tr(name); }
        set { name = value; }
    }

    public string Description
    {
        get { return Loc.Tr(description); }
        set { description = value; }
    }

    public string LogName { get { return name; } }

    public List<string> Properties
    {
        get { return properties.ConvertAll(p => Loc.Format(p.Key, p.Value)); }
    }

    public float Cooldown { get; set; }

    public float ActiveDuration { get; protected set; } = 2f;

    public Skill()
    {
        Name = "No skill";
        Description = "";
        Cooldown = 0f;
    }

    protected void AddProperty(string template, params object[] args)
    {
        properties.Add(new KeyValuePair<string, object[]>(template, args));
    }

    public virtual bool Execute() { return true; }

    public virtual void Update() { }

    public virtual void Cancel() { }

    protected bool Fail(string reason)
    {
        Plugin.Log.LogWarning($"{LogName} skill failed: {reason}.");
        return false;
    }
}