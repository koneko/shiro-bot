using System;

namespace Discord.Commands;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class UsageAttribute : Attribute
{
    public string Value { get; }

    public UsageAttribute(string value)
    {
        Value = value;
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ExampleAttribute : Attribute
{
    public string Value { get; }

    public ExampleAttribute(string value)
    {
        Value = value;
    }
}