using System;

namespace COE.AI.Patcher.Patches.Test
{
    public class TestPatch : Patch
    {
        [Patch("TestPatch", Message = "Test patch application")]
        public void ApplyTestPatch()
        {
            Console.WriteLine("This is a test patch!");
        }
    }
}
