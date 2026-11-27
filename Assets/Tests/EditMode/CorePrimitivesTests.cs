using NUnit.Framework;
using UnityEngine;
using EternalEchoes.Core;

namespace EternalEchoes.Tests.EditMode
{
    public class CorePrimitivesTests
    {
        [Test]
        public void FloatVariable_SetAndApplyChange_InvokesOnValueChanged()
        {
            var floatVar = ScriptableObject.CreateInstance<FloatVariable>();
            float lastReceived = -1f;
            int callCount = 0;
            floatVar.OnValueChanged += v =>
            {
                lastReceived = v;
                callCount++;
            };

            floatVar.SetValue(10f);
            Assert.AreEqual(10f, floatVar.Value);
            Assert.AreEqual(10f, lastReceived);
            Assert.AreEqual(1, callCount);

            // Setting identical value should not fire redundant notifications
            floatVar.SetValue(10f);
            Assert.AreEqual(1, callCount);

            floatVar.ApplyChange(-3.5f);
            Assert.AreEqual(6.5f, floatVar.Value, 0.001f);
            Assert.AreEqual(6.5f, lastReceived, 0.001f);
            Assert.AreEqual(2, callCount);

            Object.DestroyImmediate(floatVar);
        }

        [Test]
        public void GameEvent_Raise_NotifiesRegisteredListenerOnly()
        {
            var gameEvent = ScriptableObject.CreateInstance<GameEvent>();
            var go = new GameObject("TestListener");
            var listener = go.AddComponent<GameEventListener>();

            int invoked = 0;
            listener.Response.AddListener(() => invoked++);
            listener.Event = gameEvent;

            gameEvent.Raise();
            Assert.AreEqual(1, invoked);

            listener.Event = null;
            gameEvent.Raise();
            Assert.AreEqual(1, invoked);

            listener.Event = gameEvent;
            gameEvent.Raise();
            Assert.AreEqual(2, invoked);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(gameEvent);
        }

        [Test]
        public void InputReader_EnablePlayerAndUIInput_DoesNotThrow()
        {
            var reader = ScriptableObject.CreateInstance<InputReader>();

            Assert.DoesNotThrow(() => reader.EnablePlayerInput());
            Assert.DoesNotThrow(() => reader.EnableUIInput());
            Assert.DoesNotThrow(() => reader.DisableAllInput());

            Object.DestroyImmediate(reader);
        }
    }
}
