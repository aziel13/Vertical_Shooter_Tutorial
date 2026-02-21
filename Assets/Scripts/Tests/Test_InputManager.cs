using System.Collections;
using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Tests
{
    public class Test_InputManager : InputTestFixture
    {
        private const int PlayerNumber = 1;
        private InputActionMap m_InputMap;
        private InputActions m_InputActions;
        
        [SetUp]
        public override void Setup()
        {
            
        }

        // A UnityTest behaves like a coroutine in PlayMode
        // and allows you to yield null to skip a frame in EditMode
        [UnityTest]
        public IEnumerator Test_InputManagerWithEnumeratorPasses()
        {
            // Use the Assert class to test conditions.
            // yield to skip a frame
            yield return null;
        }
    }
}