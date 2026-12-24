namespace MiniHttpServer.Framework.Attributes;

public class FormDataAttribute : Attribute
{
    public string? Name { get; }

    public FormDataAttribute() { }

    public FormDataAttribute(string name)
    {
        Name = name;
    }
}
