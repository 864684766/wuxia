using System;
using System.Collections.Generic;

namespace WyjhlPixel.Core.Scenes;

public sealed class SceneStack
{
    private readonly Stack<IScene> _stack = new();

    public IScene? Current => _stack.Count == 0 ? null : _stack.Peek();

    public void Push(IScene scene)
    {
        _stack.Push(scene);
        scene.OnEnter();
    }

    public void Pop()
    {
        if (_stack.Count == 0) return;
        var s = _stack.Pop();
        s.OnExit();
    }

    public void Replace(IScene scene)
    {
        if (_stack.Count > 0)
            Pop();
        Push(scene);
    }

    public void Clear()
    {
        while (_stack.Count > 0)
            Pop();
    }
}

