using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Where the islands look from in edit mode (B205): a Scene view that has no camera yet adds no eye and throws nothing.
public class IslandEyesTests
{
    static readonly FieldInfo SceneCamera = typeof(SceneView).GetField("m_Camera", BindingFlags.NonPublic | BindingFlags.Instance);
    static readonly FieldInfo LastScene = typeof(SceneView).GetField("s_LastActiveSceneView", BindingFlags.NonPublic | BindingFlags.Static);

    [Test]
    public void ASceneViewWithNoCameraAddsNoEyeAndThrowsNothing()
    {
        Assert.That(SceneCamera, Is.Not.Null);
        Assert.That(LastScene, Is.Not.Null);
        var before = LastScene.GetValue(null);
        var view = ScriptableObject.CreateInstance<SceneView>();
        var made = SceneCamera.GetValue(view);
        try
        {
            SceneCamera.SetValue(view, null);
            LastScene.SetValue(null, view);
            Assert.That(SceneView.lastActiveSceneView, Is.SameAs(view));
            Assert.That(SceneView.lastActiveSceneView.camera, Is.Null);
            var eyes = new List<Vector2>();
            Assert.DoesNotThrow(() => Islands.Eyes(eyes));
            Assert.That(eyes.Count, Is.GreaterThanOrEqualTo(1));
        }
        finally
        {
            SceneCamera.SetValue(view, made);
            LastScene.SetValue(null, before);
            Object.DestroyImmediate(view);
        }
    }
}
