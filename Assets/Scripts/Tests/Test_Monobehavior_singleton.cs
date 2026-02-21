using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Tests
{
    public class Test_Monobehavior_singleton : InputTestFixture
    {
        
        [UnityTest]
        [Category("Test Monobehavior Singleton")]
        public IEnumerator Test_Monobehavior_singletonInstanceIsSetToFirstGameManager()
        {
            
            GameObject gameManagerObject =  new GameObject();
 
            GameManager gm1 = gameManagerObject.AddComponent<GameManager>();
             
            yield return null;
            
            Assert.IsNotNull(gm1);
            
            Assert.IsNotNull(GameManager.Instance);

            Assert.AreSame(gm1.gameObject, GameManager.Instance.gameObject);
            
        }

        [UnityTest] [Category("Test Monobehavior Singleton")]
        public IEnumerator Test_Monobehavior_singletonInstanceIsNullWhenGameManagerIsDestroyed()
        {
            
            GameObject gameManagerObject =  new GameObject();
 
            GameManager gm1 = gameManagerObject.AddComponent<GameManager>();
             
            yield return null;
            
            Assert.IsNotNull(gm1);
            
            Assert.IsNotNull(GameManager.Instance);

            GameObject.Destroy(gameManagerObject);
               
            yield return null;

            Assert.IsNull(GameManager.Instance);

        }
        
        
        [UnityTest]
        [Category("Test Monobehavior Singleton")]
        public IEnumerator Test_Monobehavior_singleton_OnlyOneGameManagerAllowed()
        {
            
            
            GameObject gameManagerObject =  new GameObject();
            GameObject gameManagerObject2 =  new GameObject();

            GameManager gm1 = gameManagerObject.AddComponent<GameManager>();
            GameManager gm2 = gameManagerObject2.AddComponent<GameManager>();
            
            yield return null;
            UnityEngine.Assertions.Assert.IsNotNull(gameManagerObject);
            UnityEngine.Assertions.Assert.IsNotNull(gm1);
            
            UnityEngine.Assertions.Assert.IsNull(gameManagerObject2);
 
            
        }

         /*
        [UnityTest]
        public IEnumerator Test_Monobehavior_singletonWithEnumeratorPasses()
        {
            
            yield return null;
        }*/
    }
}