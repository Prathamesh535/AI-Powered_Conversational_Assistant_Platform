using System;

namespace COE.AI.Patcher
{
    public class PatchAttribute : Attribute
    {
        readonly string name;

        public PatchAttribute(string name)
        {
            this.name = name;
        }

        public string Name
        {
            get { return name; }
        }

        public string Message { get; set; }
    }
}
