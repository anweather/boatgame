// Stand-ins for the Unity attributes a rule may carry: they do nothing here; [Range] on a number also gives its slider on the page its two ends.
namespace UnityEngine
{
    [System.AttributeUsage(System.AttributeTargets.Field, AllowMultiple = true)]
    public sealed class TooltipAttribute : System.Attribute
    {
        public readonly string tooltip;

        public TooltipAttribute(string tooltip) => this.tooltip = tooltip;
    }

    [System.AttributeUsage(System.AttributeTargets.Field, AllowMultiple = true)]
    public sealed class RangeAttribute : System.Attribute
    {
        public readonly float min, max;

        public RangeAttribute(float min, float max)
        {
            this.min = min;
            this.max = max;
        }
    }

    [System.AttributeUsage(System.AttributeTargets.Field | System.AttributeTargets.Property, AllowMultiple = true)]
    public sealed class HeaderAttribute : System.Attribute
    {
        public readonly string header;

        public HeaderAttribute(string header) => this.header = header;
    }

    [System.AttributeUsage(System.AttributeTargets.Field)]
    public sealed class SerializeField : System.Attribute { }
}
